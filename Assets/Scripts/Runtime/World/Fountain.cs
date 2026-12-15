using System.Collections.Generic;

namespace SlimesRevenge
{
    /// <summary>
    /// A drinking source on the floor (docs/design/growth.md#fountains): a flask holds one drink,
    /// a tank several drinks of one or more liquids. Gather takes one drink per action, in order;
    /// an empty fountain is removed.
    /// </summary>
    public sealed class Fountain
    {
        private readonly Queue<Substance> drinks;

        private Fountain(IEnumerable<Substance> drinks)
        {
            this.drinks = new Queue<Substance>();
            foreach (var drink in drinks)
            {
                this.drinks.Enqueue(
                    drink ?? throw new System.ArgumentNullException(nameof(drinks), "A null drink.")
                );
            }
        }

        /// <summary>One drink.</summary>
        public static Fountain Flask(Substance drink) => new Fountain(new[] { drink });

        /// <summary>Several drinks, taken in the order given.</summary>
        public static Fountain Tank(params Substance[] drinks) => new Fountain(drinks);

        public int Drinks => drinks.Count;

        public bool IsEmpty => drinks.Count == 0;

        /// <summary>The drink the next Gather takes; null when empty.</summary>
        public Substance Next => drinks.Count > 0 ? drinks.Peek() : null;

        public bool TryDrink(out Substance drink)
        {
            if (drinks.Count == 0)
            {
                drink = null;
                return false;
            }

            drink = drinks.Dequeue();
            return true;
        }
    }
}
