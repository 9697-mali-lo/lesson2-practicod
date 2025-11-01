using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace lesson2_practicod
{
    internal class HtmlParser
    {


        public List<string> SplitHtml(string html)
        {
            var matches = Regex.Matches(html, @"<[^>]+>|[^<]+");
            List<string> parts = new List<string>();

            foreach (Match match in matches)
            {
                string value = match.Value.Trim();
                if (!string.IsNullOrEmpty(value))
                    parts.Add(value);
            }

            return parts;
        }
    }

}

