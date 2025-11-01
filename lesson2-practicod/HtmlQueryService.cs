using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson2_practicod
{
    internal class HtmlQueryService
    {
        private readonly HtmlElement _root;

        public HtmlQueryService(HtmlElement root)
        {
            _root = root;
        }

        public List<HtmlElement> Query(string selector)
        {
            // פירוק השאילתה לפי רווחים – כל חלק מייצג "שלב" בהיררכיה
            var parts = selector.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            // מתחילים מהשורש
            var currentElements = new List<HtmlElement> { _root };

            foreach (var part in parts)
            {
                // חיפוש האלמנטים המתאימים בחלק הזה של הסלקטור
                currentElements = FindMatches(currentElements, part);
            }

            return currentElements;
        }

        private List<HtmlElement> FindMatches(List<HtmlElement> roots, string selectorPart)
        {
            List<HtmlElement> results = new();

            foreach (var root in roots)
            {
                results.AddRange(FindDescendants(root).Where(e => MatchesSelector(e, selectorPart)));
            }

            return results;
        }

        private IEnumerable<HtmlElement> FindDescendants(HtmlElement element)
        {
            // חיפוש רקורסיבי של כל הצאצאים
            foreach (var child in element.Children)
            {
                yield return child;

                foreach (var desc in FindDescendants(child))
                    yield return desc;
            }
        }

        private bool MatchesSelector(HtmlElement element, string selectorPart)
        {
            // דוגמה: div#mydiv.class1.class2

            string tag = null;
            string id = null;
            List<string> classes = new();

            var buffer = selectorPart;
            // חיפוש id
            var idIndex = buffer.IndexOf('#');
            if (idIndex >= 0)
            {
                var after = buffer.Substring(idIndex + 1);
                var end = after.IndexOfAny(new[] { '.', '#' });
                id = end >= 0 ? after[..end] : after;
                buffer = buffer.Replace("#" + id, "");
            }

            // חיפוש classים
            while (buffer.Contains('.'))
            {
                var dotIndex = buffer.IndexOf('.');
                var after = buffer.Substring(dotIndex + 1);
                var end = after.IndexOfAny(new[] { '.', '#' });
                string className = end >= 0 ? after[..end] : after;
                classes.Add(className);
                buffer = buffer.Replace("." + className, "");
            }

            tag = buffer.Trim();
            if (tag == "") tag = null;

            // השוואה בפועל
            if (tag != null && !string.Equals(element.Name, tag, StringComparison.OrdinalIgnoreCase))
                return false;

            if (id != null && !string.Equals(element.Id, id, StringComparison.OrdinalIgnoreCase))
                return false;

            if (classes.Any() && !classes.All(c => element.Classes.Contains(c)))
                return false;

            return true;
        }
    }

}

