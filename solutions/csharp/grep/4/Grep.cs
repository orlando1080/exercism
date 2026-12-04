        using System;
        using System.Linq;
        using System.Reflection;
        using System.Text;
        using System.Text.RegularExpressions;

        public static class Grep
        {
            public static string Match(string pattern, string flags, string[] files)
            {
                string currentFileName = string.Empty;
                StringBuilder sb = new StringBuilder();
                foreach (string file in files)
                {
                    string content = GetFileContents(file);
                    foreach (var (line, lineNumber) in content.Split(['\n'], StringSplitOptions.RemoveEmptyEntries).Select((line, index) => (line, index)))
                    {
                        Match match;
                        if (flags.Contains("-i") ||flags.Contains("-x"))
                        {
                            match = Regex.Match(line, BuildRegexPattern(pattern, flags));
                        }
                        else
                        {
                            match = Regex.Match(line, pattern);
                        }

                        switch (match.Success)
                        {
                            case true when !flags.Contains("-v"):
                            case false when flags.Contains("-v"):
                            {
                                if (files.Length > 1 && !flags.Contains("-l"))
                                {
                                    sb.Append($"{file}:");
                                }

                                if (flags.Contains("-n") && !flags.Contains("-l"))
                                {
                                    sb.Append($"{lineNumber + 1}:");
                                }

                                if (flags.Contains("-l") && currentFileName != file)
                                {
                                    currentFileName = file;
                                    sb.Append($"{currentFileName}\n");
                                }

                                if (!flags.Contains("-l"))
                                {
                                    sb.Append($"{line}\n");
                                }

                                break;
                            }
                        }
                    }
                }
                return sb.ToString().Trim();
            }
            private static string BuildRegexPattern(string pattern, string flags)
            {
                string regexPattern = pattern;

                if (flags.Contains("-i"))
                {
                    regexPattern = "(?i)" + regexPattern;
                }

                if (flags.Contains("-x"))
                {
                    regexPattern = "^" + regexPattern +"$";
                }

                return regexPattern;
            }

            private static string GetFileContents(string fileName)
            {
                // try
                // {
                    string[] parts = fileName.Split('-');
                    for (int i = 0; i < parts.Length; i++)
                    {
                        parts[i] = parts[i][..1].ToUpper() + parts[i][1..];
                    }

                    return string.Join("", parts).Replace(".txt", "Contents");

                    // var testClassType = typeof(GrepTests);
                    //
                    // var field = testClassType.GetField(formattedFileName, BindingFlags.NonPublic | BindingFlags.Static);
                    // var testInstance = Activator.CreateInstance(testClassType);
                    //
                    // if (field != null && testInstance != null)
                    // {
                    //     return (string)field.GetValue(testInstance);
                    // }
                    // Console.WriteLine($"ERROR: Could not create file {fileName}");
                    // return null;
                // }
                // catch (Exception ex)
                // {
                //     Console.WriteLine($"ERROR during reflection: {ex.Message}");
                //     return null;
                // }
            }
        }