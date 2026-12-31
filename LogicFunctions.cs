using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

static string EvaluateStringLogic(List<string> str_list){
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
                str_list.RemoveRange(j, i);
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
                str_list.RemoveRange(i - 1, i);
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
                str_list.RemoveRange(i - 1, i);
                i++;
            }
        }
    }
    
    for (int i = 0; i < str_list.Count; i++)
        if (str_list[i] == "t" || str_list[i] == "f" || str_list[i] == "x")
            return str_list[i];

    return "x";
}

static string EvaluateStringRecurring(List<string> str_list){
    var opening_index = -1;
    var closing_index = -1;

    while (opening_index == -1 || closing_index == -1) {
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
            return EvaluateStringLogic(str_list);
    
        var sublist_elements = str_list.GetRange(opening_index + 1, closing_index - opening_index - 1);
        str_list.RemoveRange(opening_index, closing_index - opening_index + 1);
        str_list.Insert(opening_index, EvaluateStringRecurring(sublist_elements));

        opening_index = -1;
        closing_index = -1;
        count = 0;
    }
    
    return EvaluateStringLogic(str_list);
}

static string EvaluateString(string str){
    // Treating the initial string
    string[] initial_split = Regex.Split(str, @"(\(|\)|&&|--|\|\|)");

    var split_elements = new List<string>(initial_split);

    split_elements.RemoveAll(s => s == " ");
    split_elements.RemoveAll(s => s == "");
        
    for (int i = 0; i < split_elements.Count; i++){
        split_elements[i] = string.Join("", split_elements[i].Split(default(string[]), StringSplitOptions.RemoveEmptyEntries));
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
        return "x";

    // Everything seems bare-minimum right, so we start:
    
    return EvaluateStringRecurring(split_elements);
}

static void Main() {
    List<string> itemList = new List<string>
    {"------t && (f || t)"};

    foreach (string item in itemList) {
        Console.WriteLine(EvaluateString(item));
    }
}

Main();