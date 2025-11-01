using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace lesson2_practicod
{
    internal class HtmlTreeBuilder
    {
        private HtmlHelper helper = HtmlHelper.Instance;

        public HtmlElement BuildTree(List<string> elements)
        {
            HtmlElement root = new HtmlElement { Name = "root" };
            HtmlElement current = root;

            foreach (var element in elements)
            {
                if (element.StartsWith("</"))
                {
                    // תגית סוגרת → חזרה ל-parent
                    current = current.Parent ?? current;
                }
                else if (element.StartsWith("<"))
                {
                    // תגית פתיחה
                    string tagContent = element.Trim('<', '>');
                    string tagName = Regex.Match(tagContent, @"^\S+").Value;

                    if (!helper.IsHtmlTag(tagName))
                    {
                        // לא תגית מוכרת → התעלמות
                        continue;
                    }

                    HtmlElement newElement = new HtmlElement
                    {
                        Name = tagName,
                        Parent = current
                    };

                    // פריקת Attributes
                    var attrMatches = Regex.Matches(tagContent, @"(\S+)=""(.*?)""");
                    foreach (Match m in attrMatches)
                    {
                        newElement.Attributes.Add(m.Value);
                        if (m.Groups[1].Value == "id")
                            newElement.Id = m.Groups[2].Value;
                        if (m.Groups[1].Value == "class")
                            newElement.Classes.AddRange(m.Groups[2].Value.Split(' '));
                    }

                    current.Children.Add(newElement);

                    // אם לא self-closing → האלמנט החדש הוא current
                    if (!helper.IsSelfClosing(tagName) && !tagContent.EndsWith("/"))
                        current = newElement;
                }
                else
                {
                    // טקסט פנימי
                    current.InnerHtml += element;
                }
            }

            return root;
        }
    }

}
