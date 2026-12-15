using System;
using System.Collections.Generic;
using System.Reflection;
using Unity.Behavior;
using UnityEngine;

namespace SlimesRevenge
{
    /// <summary>
    /// Builds turn-based Unity Behavior graphs (select → intent) for creature personalities.
    /// Uses reflection because BranchingConditionComposite / SequenceComposite are internal.
    /// A member the package no longer has throws <see cref="InvalidOperationException"/>
    /// naming it: a silent null would leave every mob without a working graph.
    /// </summary>
    public static class CreaturePolicyGraphs
    {
        private const BindingFlags AnyInstance =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        private static readonly object Gate = new object();
        private static BehaviorGraph aggressive;
        private static BehaviorGraph cowardly;
        private static BehaviorGraph passive;

        private static Type BranchType => RequireType("Unity.Behavior.BranchingConditionComposite");
        private static Type SequenceType => RequireType("Unity.Behavior.SequenceComposite");

        public static Type RequireType(string fullName) =>
            typeof(BehaviorGraph).Assembly.GetType(fullName) ?? throw Missing("type", fullName);

        public static PropertyInfo RequireProperty(Type type, string name) =>
            type.GetProperty(name, AnyInstance) ?? throw Missing("property", $"{type.Name}.{name}");

        public static FieldInfo RequireField(Type type, string name) =>
            type.GetField(name, AnyInstance) ?? throw Missing("field", $"{type.Name}.{name}");

        public static MethodInfo RequireMethod(Type type, string name) =>
            type.GetMethod(name, AnyInstance) ?? throw Missing("method", $"{type.Name}.{name}");

        private static InvalidOperationException Missing(string kind, string name) =>
            new InvalidOperationException(
                $"Unity.Behavior has no {kind} '{name}'. The package changed its internals; "
                    + "update CreaturePolicyGraphs before using this package version."
            );

        public static BehaviorGraph For(CreaturePersonality personality)
        {
            EnsureBuilt();
            return personality switch
            {
                CreaturePersonality.Cowardly => cowardly,
                CreaturePersonality.Passive => passive,
                _ => aggressive,
            };
        }

        public static void BindOwner(BehaviorGraph graph, GameObject owner)
        {
            var module = RootModule(graph);
            RequireProperty(module.GetType(), "GameObject").SetValue(module, owner);
        }

        private static void EnsureBuilt()
        {
            if (aggressive != null)
            {
                return;
            }

            lock (Gate)
            {
                if (aggressive != null)
                {
                    return;
                }

                aggressive = Build(BuildAggressiveRoot());
                cowardly = Build(BuildCowardlyRoot());
                passive = Build(BuildPassiveRoot());
            }
        }

        private static Unity.Behavior.Action Select<T>()
            where T : Unity.Behavior.Action
        {
            return (Unity.Behavior.Action)Activator.CreateInstance(typeof(T));
        }

        private static Condition Cond<T>()
            where T : Condition
        {
            return (Condition)Activator.CreateInstance(typeof(T));
        }

        private static Node BuildAggressiveRoot()
        {
            // adjacent? Attack : (aggroed | vision)? Chase : WanderOrIdle
            var chaseOrWander = Branch(
                requireAll: false,
                new Condition[] { Cond<IsAggroedCondition>(), Cond<PlayerInVisionCondition>() },
                Select<ChaseAction>(),
                Select<WanderOrIdleAction>()
            );
            return Branch(
                requireAll: true,
                new Condition[] { Cond<PlayerAdjacentCondition>() },
                Select<AttackAction>(),
                chaseOrWander
            );
        }

        private static Node BuildCowardlyRoot()
        {
            // (aggroed & adjacent)? Attack : Sequence(ClearAggro, vision? Flee : WanderOrIdle)
            var afterDisengage = Branch(
                requireAll: true,
                new Condition[] { Cond<PlayerInVisionCondition>() },
                Select<FleeAction>(),
                Select<WanderOrIdleAction>()
            );
            var disengage = Sequence(Select<ClearAggroAction>(), afterDisengage);
            return Branch(
                requireAll: true,
                new Condition[] { Cond<IsAggroedCondition>(), Cond<PlayerAdjacentCondition>() },
                Select<AttackAction>(),
                disengage
            );
        }

        private static Node BuildPassiveRoot()
        {
            // aggroed? AggressiveTree : WanderOrIdle
            return Branch(
                requireAll: true,
                new Condition[] { Cond<IsAggroedCondition>() },
                BuildAggressiveRoot(),
                Select<WanderOrIdleAction>()
            );
        }

        private static Node Branch(
            bool requireAll,
            Condition[] conditions,
            Node ifTrue,
            Node ifFalse
        )
        {
            var branch = Activator.CreateInstance(BranchType, nonPublic: true);
            RequireProperty(BranchType, "RequiresAllConditions").SetValue(branch, requireAll);
            RequireProperty(BranchType, "Conditions")
                .SetValue(branch, new List<Condition>(conditions));
            RequireField(BranchType, "True").SetValue(branch, ifTrue);
            RequireField(BranchType, "False").SetValue(branch, ifFalse);

            var composite = (Composite)branch;
            if (ifTrue != null)
            {
                composite.Add(ifTrue);
            }

            if (ifFalse != null)
            {
                composite.Add(ifFalse);
            }

            return (Node)branch;
        }

        private static Node Sequence(params Node[] children)
        {
            var sequence = Activator.CreateInstance(SequenceType, nonPublic: true);
            var composite = (Composite)sequence;
            foreach (var child in children)
            {
                composite.Add(child);
            }

            return (Node)sequence;
        }

        private static BehaviorGraph Build(Node root)
        {
            var graph = ScriptableObject.CreateInstance<BehaviorGraph>();
            graph.hideFlags = HideFlags.HideAndDontSave;
            var moduleType = RequireType("Unity.Behavior.BehaviorGraphModule");
            var module = Activator.CreateInstance(moduleType, nonPublic: true);
            RequireField(moduleType, "Root").SetValue(module, root);

            var list = (System.Collections.IList)
                RequireField(typeof(BehaviorGraph), "Graphs").GetValue(graph);
            list.Add(module);

            RequireMethod(moduleType, "InitializeNodes").Invoke(module, null);

            WireConditionGraphs(root, module);
            return graph;
        }

        private static void WireConditionGraphs(Node node, object module)
        {
            if (node == null)
            {
                return;
            }

            if (BranchType.IsInstanceOfType(node))
            {
                var conditions =
                    (IList<Condition>)RequireProperty(BranchType, "Conditions").GetValue(node);
                var graphField = RequireField(typeof(Condition), "Graph");
                foreach (var condition in conditions)
                {
                    graphField.SetValue(condition, module);
                }

                WireConditionGraphs((Node)RequireField(BranchType, "True").GetValue(node), module);
                WireConditionGraphs((Node)RequireField(BranchType, "False").GetValue(node), module);
            }

            if (node is Composite composite)
            {
                foreach (var child in composite.Children)
                {
                    WireConditionGraphs(child, module);
                }
            }
        }

        private static object RootModule(BehaviorGraph graph)
        {
            var list = (System.Collections.IList)
                RequireField(typeof(BehaviorGraph), "Graphs").GetValue(graph);
            return list.Count > 0
                ? list[0]
                : throw new InvalidOperationException("Behavior graph has no module.");
        }
    }
}
