using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace WpfApp_7
{
    public partial class MainWindow : Window
    {
        private string EnglishPath = @"D:\ProjectsCsharp\C#2026_mobile\WpfApp_7\WpfApp_7\EnglishWords.txt";
        private string UkrainianPath = @"D:\ProjectsCsharp\C#2026_mobile\WpfApp_7\WpfApp_7\UkrainianWords.txt";
        private string FrenchPath = @"D:\ProjectsCsharp\C#2026_mobile\WpfApp_7\WpfApp_7\FrenchWords.txt";
        private string ImagesListPath = @"D:\ProjectsCsharp\C#2026_mobile\WpfApp_7\WpfApp_7\url.txt";
        private string ImagesFolderPath = @"D:\ProjectsCsharp\C#2026_mobile\WpfApp_7\WpfApp_7\Images\";

        private Random rnd = new Random();
        private string[] wordsEn;
        private string[] wordsUa;
        private string[] wordsFr;
        private string[] imagesList;

        private int currentWordIndex;
        private int currentQuestionLang;

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
             wordsEn = ReadWordsFromTxt(EnglishPath);
             wordsUa = ReadWordsFromTxt(UkrainianPath);
             wordsFr = ReadWordsFromTxt(FrenchPath);
             imagesList = ReadWordsFromTxt(ImagesListPath);
        }

        private string[] ReadWordsFromTxt(string path)
        {
            List<string> list = new List<string>();
            if (File.Exists(path))
            {
                using (StreamReader r = new StreamReader(path))
                {
                    string line;
                    while ((line = r.ReadLine()) != null)
                    {
                        string[] parts = line.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        list.AddRange(parts);
                    }
                }
            }
            else
            {
                MessageBox.Show($"File isn't found:\n{path}", "Error");
            }
            return list.ToArray();
        }

        private void GenerateNextWord()
        {
            currentQuestionLang = rnd.Next(1, 4);
            currentWordIndex = rnd.Next(0, wordsEn.Length);

            string currentWordText = "";
            if (currentQuestionLang == 1) currentWordText = wordsUa[currentWordIndex];
            else if (currentQuestionLang == 2) currentWordText = wordsEn[currentWordIndex];
            else if (currentQuestionLang == 3) currentWordText = wordsFr[currentWordIndex];

            WordImage.Visibility = Visibility.Collapsed;
            WordToTranslate.Visibility = Visibility.Visible;
            WordToTranslate.Text = currentWordText;

            int showImageRoll = rnd.Next(0, 2);

            if (imagesList != null && imagesList.Length > currentWordIndex)
            {
                string imageName = imagesList[currentWordIndex];

                if (showImageRoll == 1 && imageName != "-" && imageName != "none")
                {
                    string fullImagePath = ImagesFolderPath + imageName;

                    if (File.Exists(fullImagePath))
                    {
                        WordToTranslate.Visibility = Visibility.Collapsed;
                        WordImage.Visibility = Visibility.Visible;

                        WordImage.Source = new BitmapImage(new Uri(fullImagePath, UriKind.Absolute));
                    }
                }
            }
        }

        private void BtnWithTests_Click(object sender, RoutedEventArgs e)
        {
            MainMenu.Visibility = Visibility.Collapsed;
            Learning.Visibility = Visibility.Visible;
            WithTest.Visibility = Visibility.Visible;
            WithoutTest.Visibility = Visibility.Collapsed;

            GenerateNextWord();
            GenerateTestButtons();
        }

        private void BtnWithoutTests_Click(object sender, RoutedEventArgs e)
        {
            MainMenu.Visibility = Visibility.Collapsed;
            Learning.Visibility = Visibility.Visible;
            WithoutTest.Visibility = Visibility.Visible;
            WithTest.Visibility = Visibility.Collapsed;

            answer.Text = "";
            GenerateNextWord();
        }

        private void GenerateTestButtons()
        {
            string[] lang1 = null; 
            string[] lang2 = null;

            if (currentQuestionLang == 1) 
            { 
                lang1 = wordsEn; 
                lang2 = wordsFr; 
            }
            else if (currentQuestionLang == 2) 
            { 
                lang1 = wordsUa; 
                lang2 = wordsFr; 
            }
            else 
            { 
                lang1 = wordsEn; 
                lang2 = wordsUa; 
            }

            int correctLangRoll = rnd.Next(1, 3);
            string[] correctLang = (correctLangRoll == 1) ? lang1 : lang2;
            string[] otherLang = (correctLangRoll == 1) ? lang2 : lang1;

            string correctAnswer = correctLang[currentWordIndex];
            List<string> options = new List<string> { correctAnswer };

            while (options.Count < 2)
            {
                string wrongWord = correctLang[rnd.Next(0, correctLang.Length)];
                if (!options.Contains(wrongWord))
                {
                    options.Add(wrongWord);
                }
            }

            while (options.Count < 4)
            {
                string wrongWord = otherLang[rnd.Next(0, otherLang.Length)];
                if (!options.Contains(wrongWord))
                {
                    options.Add(wrongWord);
                }
            }

            options = options.OrderBy(x => rnd.Next()).ToList();

            btnVariant1.Content = options[0]; 
            btnVariant2.Content = options[1];
            btnVariant3.Content = options[2]; 
            btnVariant4.Content = options[3];

            btnVariant1.Visibility = Visibility.Visible; 
            btnVariant2.Visibility = Visibility.Visible;
            btnVariant3.Visibility = Visibility.Visible; 
            btnVariant4.Visibility = Visibility.Visible;
        }

        private void CheckTestAnswer_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;
            string userAnswer = clickedButton.Content.ToString();

            if (userAnswer == wordsEn[currentWordIndex] || userAnswer == wordsUa[currentWordIndex] || userAnswer == wordsFr[currentWordIndex])
            {
                TxtResult.Text = "";
                GenerateNextWord();
                GenerateTestButtons();
            }
            else
            {
                TxtResult.Text = "Wrong!";
                clickedButton.Visibility = Visibility.Hidden;
            }
        }

        private void Check_Click(object sender, RoutedEventArgs e)
        {
            string userInput = answer.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(userInput)) return;

            if (userInput == wordsEn[currentWordIndex].ToLower() || userInput == wordsUa[currentWordIndex].ToLower() || userInput == wordsFr[currentWordIndex].ToLower())
            {
                TxtResult.Text = "";
                answer.Text = "";
                GenerateNextWord();
            }
            else
            {
                TxtResult.Text = "Wrong!";
            }
        }

        private void Answer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) Check_Click(sender, e);
        }
    }
}