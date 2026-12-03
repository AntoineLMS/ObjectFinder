using System;
using System.Collections.Generic;
using ObjectFinder.Model;

namespace ObjectFinder.Services
{
    public static class FileDataParser
    {
        private const int CONST_INDENTATION_SIZE = 3;
        private const string CONST_FORMAT_MESSAGE = "File not in the correct format";
        public static List<Item> Parse(string[] lines)
        {
            var itemList = new List<Item>();
            List<string> fullPath = [];
            
            foreach (string line in lines)
            {
                if (line.Contains("Item:"))
                {
                    var item = new Item(line.Split(":")[1].Trim(), [.. fullPath]);
                    itemList.Add(item);
                }
                else
                {
                    if(!line.Contains('+'))
                        throw new FormatException($"{CONST_FORMAT_MESSAGE} - Char + Expected for path");

                    var lineData = line.Split("+");
                    var indent_lvl = ComputeIndentLvl(lineData[0]);

                    if (indent_lvl > fullPath.Count)
                    {
                        if(indent_lvl - fullPath.Count > 1)
                            throw new FormatException($"{CONST_FORMAT_MESSAGE} - Indentation is not correct");
                        fullPath.Add(lineData[1].Trim());
                    }
                    else
                    {
                        fullPath = fullPath[..indent_lvl];
                        fullPath.Add(lineData[1].Trim());
                    }
                }
            }
            return itemList;
        }
        private static int ComputeIndentLvl(string indent) => indent.Length / CONST_INDENTATION_SIZE;
    }
}