using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;

namespace ChangedSpecialMod.Common.Systems.TagObjects
{
    public class TagObjectList<T> where T : TagObject
    {
        public List<T> elements = new List<T>();

        public virtual void Init()
        {
            // Child classes populate the elements list
        }
        /*
        public static T PickRandom<T>(this IEnumerable<T> items, Func<T, bool> predicate)
        {
            var matches = items.Where(predicate).ToList();

            if (matches.Count == 0)
                throw new InvalidOperationException(
                    $"No matching {typeof(T).Name} found.");

            return matches[Random.Shared.Next(matches.Count)];
        }
        */

        public T PickRandom(
            List<T> blacklist = null,
            Func<T, bool> predicate = null)
        {
            var list = elements;

            if (blacklist != null && blacklist.Count > 0)
                list = list.Where(x => !blacklist.Contains(x)).ToList();

            if (predicate != null)
                list = list.Where(predicate).ToList();

            if (list.Any())
                return Utils.SelectRandom(Main.rand, list.ToArray());

            if (elements.Any())
                return Utils.SelectRandom(Main.rand, elements.ToArray());

            return null;
        }
    }
}
