using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson2_practicod
{
    internal static class HtmlElementExtensions
    {


        public static List<HtmlElement> FindBySelector(this HtmlElement root, Selector selector)
        {
            var result = new HashSet<HtmlElement>();
            FindRecursive(root, selector, result);
            return result.ToList();
        }

        private static void FindRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> result)
        {
            if (selector == null)
                return;

            // קבלת כל הצאצאים של האלמנט הנוכחי
            var descendants = element.Descendants();

            // סינון לפי הסלקטור הנוכחי
            var matches = descendants
                .Where(e => MatchesSelector(e, selector))
                .ToList();

            // תנאי עצירה: אם זה הסלקטור האחרון
            if (selector.Child == null)
            {
                foreach (var match in matches)
                    result.Add(match);
            }
            else
            {
                // המשך חיפוש על כל אחד מהאלמנטים שמצאנו
                foreach (var match in matches)
                {
                    FindRecursive(match, selector.Child, result);
                }
            }
        }

        private static bool MatchesSelector(HtmlElement element, Selector selector)
        {
            // בדיקה לפי שם תגית
            if (!string.IsNullOrEmpty(selector.TagName) &&
                !string.Equals(element.Name, selector.TagName, System.StringComparison.OrdinalIgnoreCase))
                return false;

            // בדיקה לפי Id
            if (!string.IsNullOrEmpty(selector.Id) &&
                !string.Equals(element.Id, selector.Id, System.StringComparison.OrdinalIgnoreCase))
                return false;

            // בדיקה לפי Classes
            if (selector.Classes.Any() && !selector.Classes.All(c => element.Classes.Contains(c)))
                return false;

            return true;
        }
    

}
}
