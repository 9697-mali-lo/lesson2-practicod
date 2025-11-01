using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace lesson2_practicod
{
    internal class HtmlSerializer
    {

        private readonly HttpClient _client = new HttpClient();

        /// <summary>
        /// קוראת את ה־HTML מהאינטרנט ומחזירה אותו כמחרוזת.
        /// </summary>
        public async Task<string> LoadAsync(string url)
        {
            var response = await _client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        /// <summary>
        /// ממירה מחרוזת HTML לעץ של HtmlElement.
        /// </summary>
        public HtmlElement Parse(string html)
        {
            var regex = new Regex(@"<[^>]+>|[^<]+", RegexOptions.Singleline);
            var matches = regex.Matches(html);

            var root = new HtmlElement { Name = "root" };
            var current = root;
            var helper = HtmlHelper.Instance; // ה־Singleton של רשימות התגיות

            foreach (Match match in matches)
            {
                string token = match.Value.Trim();

                if (string.IsNullOrEmpty(token))
                    continue;

                // תגית סוגרת </div>
                if (token.StartsWith("</"))
                {
                    current = current.Parent ?? root;
                    continue;
                }

                // תגית פותחת <div ...>
                if (token.StartsWith("<"))
                {
                    bool selfClosing = token.EndsWith("/>");
                    token = token.Trim('<', '>', '/');

                    var parts = token.Split(' ', 2);
                    string tagName = parts[0];

                    if (!helper.HtmlTags.Contains(tagName))
                        continue;

                    var element = new HtmlElement { Name = tagName, Parent = current };
                    current.Children.Add(element);

                    // פירוק attributes
                    if (parts.Length > 1)
                    {
                        var attrRegex = new Regex(@"(\w+)\s*=\s*['""]?([^'""> ]+)['""]?");
                        foreach (Match attr in attrRegex.Matches(parts[1]))
                        {
                            string key = attr.Groups[1].Value;
                            string val = attr.Groups[2].Value;

                            element.Attributes.Add($"{key}={val}");

                            if (key == "id")
                                element.Id = val;
                            if (key == "class")
                                element.Classes.AddRange(val.Split(' ', StringSplitOptions.RemoveEmptyEntries));
                        }
                    }

                    // אם לא תגית שסוגרת את עצמה, יורדים רמה
                    if (!selfClosing && !helper.SelfClosingTags.Contains(tagName))
                        current = element;
                }
                else
                {
                    // טקסט פנימי
                    current.InnerHtml += token + " ";
                }
            }

            return root;
        }
    }

}

