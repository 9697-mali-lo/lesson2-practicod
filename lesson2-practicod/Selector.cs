using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson2_practicod
{
    internal class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; } = new List<string>();

        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        // פונקציה סטטית שממירה מחרוזת לשורש של עץ Selector
        public static Selector Parse(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return null;

            // חלוקה לפי רווחים – כל חלק מייצג רמה בהיררכיה
            var parts = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Selector root = null;
            Selector current = null;

            foreach (var part in parts)
            {
                var selector = ParseSingleSelector(part);

                if (root == null)
                {
                    root = selector;
                    current = root;
                }
                else
                {
                    current.Child = selector;
                    selector.Parent = current;
                    current = selector;
                }
            }

            return root;
        }

        // פונקציה פנימית לפירוק של סלקטור יחיד, לדוגמה: "div#main.content.big"
        private static Selector ParseSingleSelector(string part)
        {
            var selector = new Selector();

            string buffer = part;

            // חיפוש id (מסומן עם '#')
            int idIndex = buffer.IndexOf('#');
            if (idIndex >= 0)
            {
                var after = buffer.Substring(idIndex + 1);
                var end = after.IndexOfAny(new[] { '.', '#' });
                selector.Id = end >= 0 ? after[..end] : after;
                buffer = buffer.Replace("#" + selector.Id, "");
            }

            // חיפוש classים (מסומנים עם '.')
            while (buffer.Contains('.'))
            {
                var dotIndex = buffer.IndexOf('.');
                var after = buffer.Substring(dotIndex + 1);
                var end = after.IndexOfAny(new[] { '.', '#' });
                string className = end >= 0 ? after[..end] : after;
                selector.Classes.Add(className);
                buffer = buffer.Replace("." + className, "");
            }

            // מה שנשאר – שם תגית (אם קיים)
            string tagCandidate = buffer.Trim();
            if (!string.IsNullOrEmpty(tagCandidate))
            {
                // אפשר לבדוק אם זה שם תקין של תגית HTML לפי HtmlHelper (אם יש)
                // לדוגמה:
                // if (HtmlHelper.Instance.HtmlTags.Contains(tagCandidate.ToLower()))
                selector.TagName = tagCandidate;
            }

            return selector;
        }

        // הדפסה נוחה לעזרה בבדיקה
        public void Print(int level = 0)
        {
            Console.WriteLine($"{new string(' ', level * 2)}Selector: tag={TagName ?? "-"}, id={Id ?? "-"}, classes=[{string.Join(",", Classes)}]");
            Child?.Print(level + 1);
        }
    }

}

