using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace WordCount
{
    public class Service1 : IService1
    {
        public string WordCount(string entered_text)
        {
            if (entered_text == null || entered_text.Trim().Length == 0) //This is testing to see of nothing is enterted into the text box
            {
                return "No words have been entered. Please enter a text into the box."; //Print message if no text is entered into the box
            }

            List<char> separate = new List<char>();
            //
            //This will find all of the separate characters that are entered
            for (int seperated = 0; seperated < entered_text.Length; seperated++)
            {
                char current_charatcers = char.ToLowerInvariant(entered_text[seperated]); //This will make sure that each word will
                                                                                          //lower case, to keep thing consistent

                if (!char.IsLetterOrDigit(current_charatcers)) //Only breakes in if it not A-Z, a-z, or 0-9
                {
                    if (!separate.Contains(current_charatcers)) //Makes sure that duplicates are not printed out
                    {
                        separate.Add(current_charatcers); //This add the characters to list that will split the wirds
                    }
                }
            }

            char[] text_result = separate.ToArray(); //This will convert  List<char> separate = new List<char>() into an array
                                                     //so that I can split the words up below

            string lower = entered_text.ToLowerInvariant(); //WIll covnert everthing to lowercase to keep things consitint
            char[] separator = text_result; //will load the the list of the punctioation.
                                            //will also ne used to break apart the text so nothing is kept together 
            string[] parsed_words = lower.Split(separator, StringSplitOptions.RemoveEmptyEntries); //this will split everything thing into indivial words
                                                                                                   // will get real words and won't have any symbols or empty strings

            Dictionary<string, int> word_count = new Dictionary<string, int>(); //This will create a new Dictionary
                                                                                //The directory will each word from the text box is a string. Number of times a word appears in an int
            int i; //will be the start at the first word in the for loop
            for (i = 0; i < parsed_words.Length; i++) //starts at the first word and goes until the last inputed word
            {
                string current_word; //will be a variable for find the current word
                current_word = parsed_words[i]; //find the current word from the parsed list

                if (!word_count.ContainsKey(current_word)) //checks to see if the word current word
                                                           //has been seen before or not
                {
                    word_count[current_word] = 1;  //If it has not been read then assign it a 1 
                                                   //for it being the first instance of the word
                }
                else
                {
                    word_count[current_word]++;  //will increment the word count by one 
                                                 //because the word has already been read
                }
            }

            var decending_sort = word_count.OrderByDescending(p => p.Value).ThenBy(p => p.Key); //This will find the least number of instances of a words that was inouted into the text box

            List<string> outputLines = new List<string>();
            int decent; //be used in for loop
            for (decent = 0; decent < decending_sort.Count(); decent++) //loop will contiune until decent is less than the
                                                                        //number of words that are in decenting order
            {
                var item = decending_sort.ElementAt(decent); //This will store the number of each found word and stores it into a variable
                outputLines.Add(item.Key + ": " + item.Value); //This is basically the print. It will take the inputed word
                                                               //and then it will a colon and then will
                                                               //add the number of instances of the found word
            }

            string completeoutput = string.Join("<br/>", outputLines); //This will add a break into the list so that
                                                                       //each word is stacked vertically
            return completeoutput; //Finale output
        }
    }
}
