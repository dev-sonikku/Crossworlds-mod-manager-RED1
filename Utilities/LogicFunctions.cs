using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

partial class LogicFunctions {
    private static string EvaluateLogic(List<string> str_list){
        if (str_list.Count == 1) {
            if (str_list[0] == "t" || str_list[0] == "f")
                return str_list[0];
            else
                return "x";
        }

        // NOT
        for (int i = 0; i < str_list.Count; i++) {
            if (str_list[i] == "--") {
                var j = i;
                var invert = false;
                while (str_list[i] == "--") {
                    invert = !invert;
                    i++;
                }
                if (invert) {
                    if (str_list[i] == "f")
                        str_list[i] = "t";
                    else if (str_list[i] == "t")
                        str_list[i] = "f";
                    else {
                        return "x";
                    }
                    str_list.RemoveRange(j, i - j);
                    i = j;
                }
            }
        }
        // AND
        for (int i = 0; i < str_list.Count; i++) {
            if (str_list[i] == "&&") {
                if (i == 0 || i + 1 == str_list.Count)
                    return "x";
                else if ((str_list[i - 1] != "t" && str_list[i - 1] != "f") || (str_list[i + 1] != "t" && str_list[i + 1] != "f"))
                    return "x";
                else {
                    if (str_list[i - 1] == "t" && str_list[i + 1] == "t")
                        str_list[i + 1] = "t";
                    else
                        str_list[i + 1] = "f";
                    str_list.RemoveRange(i - 1, 2);
                    i++;
                }
            }
        }
        // OR
        for (int i = 0; i < str_list.Count; i++) {
            if (str_list[i] == "||") {
                if (i == 0 || i + 1 == str_list.Count)
                    return "x";
                else if ((str_list[i - 1] != "t" && str_list[i - 1] != "f") || (str_list[i + 1] != "t" && str_list[i + 1] != "f"))
                    return "x";
                else {
                    if (str_list[i - 1] == "f" && str_list[i + 1] == "f")
                        str_list[i + 1] = "f";
                    else
                        str_list[i + 1] = "t";
                    str_list.RemoveRange(i - 1, 2);
                    i++;
                }
            }
        }
        
        for (int i = 0; i < str_list.Count; i++)
            if (str_list[i] == "t" || str_list[i] == "f" || str_list[i] == "x")
                return str_list[i];

        return "x";
    }

    private static string EvaluateLogicEquationRecurring(List<string> str_list){
        while (true) {
            var opening_index = -1;
            var closing_index = -1;
            var count = 0;
            for (int i = 0; i < str_list.Count; i++) {
                if (str_list[i] == "(")
                    count++;
                else if (str_list[i] == ")")
                    count--;
        
                if (count > 0 && opening_index == -1)
                    opening_index = i;

                if (count == 0 && opening_index != -1){
                    closing_index = i;
                    break;
                }
            }
        
            if (opening_index == -1 || closing_index == -1)
                return EvaluateLogic(str_list);
        
            var sublist_elements = str_list.GetRange(opening_index + 1, closing_index - opening_index - 1);
            str_list.RemoveRange(opening_index, closing_index - opening_index + 1);
            str_list.Insert(opening_index, EvaluateLogicEquationRecurring(sublist_elements));
        }
    }

    /// <summary>
    /// Takes a string of a logic equation with t, f, {[, ]}, --, && or || as its tokens and evaluates it as a boolean logic function, returning an int 1, 0 or -1 based on its result. Automatically culls empty chars and lowercases t and f.
    /// Uses t as true, f as false, -- as NOT, && as AND and || as OR.
    /// Automatically replaces non-token values with "f" to catch all remaining strings for the mod config.
    /// </summary>
    /// <param name="str">String that has t, f, {[, ]}, --, && or || as its tokens.</param>
    /// <returns>1, 0 or -1: 1 is True, 0 is False, -1 is an Error in the equation</returns>
    public static int EvaluateLogicEquation(string str) {
        // Treating the initial string.
        var tokens = new List<string> { "{[", "]}", "--", "&&", "||", "f", "t" };
        string[] initial_split = Regex.Split(str, @"(\{\[|\]\}|&&|--|\|\|)");

        var split_elements = new List<string>(initial_split);

        split_elements.RemoveAll(s => s == " ");
        split_elements.RemoveAll(s => s == "");
            
        for (int i = 0; i < split_elements.Count; i++){
            split_elements[i] = string.Join("", split_elements[i].Split(default(string[]), StringSplitOptions.RemoveEmptyEntries)).ToLower();
            if (!tokens.Contains(split_elements[i])) // Also tries to replace non-token values with "f", to catch all the remaining values.
                split_elements[i] = "f";
        }

        // Basic bracket check
        var count = 0;
        foreach (string st in split_elements) {
            if (st == "(")
                count++;
            else if (st == ")")
                count--;
            if (count < 0)
                break;
        }

        if (count != 0)
            return -1;

        // Everything seems bare-minimum right, so we start:

        var evaluate_logic = EvaluateLogicEquationRecurring(split_elements);

        if (evaluate_logic == "t")
            return 1;
        else if (evaluate_logic == "f")
            return 0;
        
        return -1;
    }

    public static int EvaluateOptionIdentifiersLogic(string str, List<string> selectedOptionIdentifiers) {
        var finalString = str;
        
        foreach (string oi in selectedOptionIdentifiers)
        {
            finalString = finalString.Replace(oi, "t");
        }
        return EvaluateLogicEquation(finalString);
    }

    public static List<string> ExtractOptions(string str) {
        var finalString = str;
        
        var tokens = new List<string> { "{[", "]}", "--", "&&", "||", "f", "t" };
        string[] initial_split = Regex.Split(str, @"(\{\[|\]\}|&&|--|\|\|)");

        var split_elements = new List<string>(initial_split);

        split_elements.RemoveAll(s => s == " ");
        split_elements.RemoveAll(s => s == "");

        var options_list = new List<string>(initial_split);

        for (int i = 0; i < split_elements.Count; i++){
            if (!tokens.Contains(split_elements[i].ToLower())) // Also tries to replace non-token values with "f", to catch all the remaining values.
                options_list.Add(split_elements[i]);
        }

        return options_list;
    }
}