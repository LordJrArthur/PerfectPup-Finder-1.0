using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PerfectPup_Finder
{
    public partial class DogRecommender : Form
    {
        private string lastRecommendedBreed = null;

        public DogRecommender()
        {
            InitializeComponent();
        }

        private void DogRecommender_Load(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            // Get user values from the NumericUpDown controls
            int size = (int)sizeNumeric.Value;
            int friendliness = (int)friendlinessNumeric.Value;
            int shedding = (int)sheddingNumeric.Value;
            int trainability = (int)trainabilityNumeric.Value;
            int exercise = (int)energyNumeric.Value;

            // Create the user profile from the inputs
            int[] userProfile = new int[] { size, friendliness, shedding, trainability, exercise };

            // Define breed profiles
            var breeds = new[]
            {
    new { Name = "Australian Cattle Dog", Profile = new int[] {3, 3, 3, 4, 5} },
    new { Name = "Australian Shepherd", Profile = new int[] {4, 4, 3, 5, 5} },
    new { Name = "Basset Hound", Profile = new int[] {3, 4, 3, 2, 2} },
    new { Name = "Beagle", Profile = new int[] {2, 5, 3, 3, 4} },
    new { Name = "Belgian Malinois", Profile = new int[] {5, 3, 4, 5, 5} },
    new { Name = "Bernese Mountain Dog", Profile = new int[] {5, 5, 5, 3, 3} },
    new { Name = "Bichon Frise", Profile = new int[] {1, 5, 1, 4, 2} },
    new { Name = "Border Collie", Profile = new int[] {3, 4, 3, 5, 5} },
    new { Name = "Boston Terrier", Profile = new int[] {1, 5, 2, 4, 3} },
    new { Name = "Boxer", Profile = new int[] {4, 5, 3, 4, 4} },
    new { Name = "Brittany", Profile = new int[] {3, 4, 3, 5, 5} },
    new { Name = "Bulldog", Profile = new int[] {3, 4, 3, 2, 2} },
    new { Name = "Cane Corso", Profile = new int[] {5, 3, 3, 3, 4} },
    new { Name = "Cavalier King Charles Spaniel", Profile = new int[] {1, 5, 2, 4, 2} },
    new { Name = "Chihuahua", Profile = new int[] {1, 3, 2, 3, 2} },
    new { Name = "Cocker Spaniel", Profile = new int[] {2, 5, 3, 4, 3} },
    new { Name = "Collie", Profile = new int[] {4, 5, 4, 5, 4} },
    new { Name = "Dalmatian", Profile = new int[] {3, 4, 3, 4, 5} },
    new { Name = "Dachshund", Profile = new int[] {2, 4, 2, 3, 2} },
    new { Name = "Doberman Pinscher", Profile = new int[] {5, 3, 3, 5, 5} },
    new { Name = "English Cocker Spaniel", Profile = new int[] {3, 5, 3, 4, 3} },
    new { Name = "English Springer Spaniel", Profile = new int[] {3, 5, 3, 5, 4} },
    new { Name = "French Bulldog", Profile = new int[] {1, 5, 2, 3, 2} },
    new { Name = "German Shepherd", Profile = new int[] {5, 4, 4, 5, 5} },
    new { Name = "German Shorthaired Pointer", Profile = new int[] {4, 4, 3, 5, 5} },
    new { Name = "Golden Retriever", Profile = new int[] {4, 5, 4, 5, 4} },
    new { Name = "Great Dane", Profile = new int[] {5, 5, 3, 3, 3} },
    new { Name = "Havanese", Profile = new int[] {1, 5, 2, 4, 2} },
    new { Name = "Labrador Retriever", Profile = new int[] {4, 5, 3, 5, 4} },
    new { Name = "Maltese", Profile = new int[] {1, 5, 1, 4, 2} },
    new { Name = "Mastiff", Profile = new int[] {5, 3, 3, 3, 2} },
    new { Name = "Miniature American Shepherd", Profile = new int[] {2, 5, 3, 5, 4} },
    new { Name = "Miniature Schnauzer", Profile = new int[] {2, 5, 2, 4, 3} },
    new { Name = "Newfoundland", Profile = new int[] {5, 5, 4, 3, 3} },
    new { Name = "Papillon", Profile = new int[] {1, 5, 2, 5, 3} },
    new { Name = "Pembroke Welsh Corgi", Profile = new int[] {2, 5, 3, 5, 4} },
    new { Name = "Pomeranian", Profile = new int[] {1, 4, 3, 3, 2} },
    new { Name = "Poodle", Profile = new int[] {3, 5, 1, 5, 4} },
    new { Name = "Portuguese Water Dog", Profile = new int[] {3, 4, 3, 5, 4} },
    new { Name = "Pug", Profile = new int[] {1, 5, 2, 3, 2} },
    new { Name = "Rhodesian Ridgeback", Profile = new int[] {5, 3, 3, 4, 4} },
    new { Name = "Rottweiler", Profile = new int[] {5, 3, 3, 4, 4} },
    new { Name = "Shetland Sheepdog", Profile = new int[] {2, 5, 4, 5, 4} },
    new { Name = "Shiba Inu", Profile = new int[] {2, 3, 3, 3, 3} },
    new { Name = "Shih Tzu", Profile = new int[] {1, 5, 2, 4, 2} },
    new { Name = "Siberian Husky", Profile = new int[] {3, 5, 5, 4, 5} },
    new { Name = "Vizsla", Profile = new int[] {4, 5, 2, 5, 5} },
    new { Name = "West Highland White Terrier", Profile = new int[] {2, 4, 3, 4, 3} },
    new { Name = "Whippet", Profile = new int[] {3, 4, 2, 4, 4} },
    new { Name = "Yorkshire Terrier", Profile = new int[] {1, 4, 2, 4, 2} }
};

            // Check for exact match
            foreach (var breed in breeds)
            {
                bool exactMatch = true;
                for (int i = 0; i < userProfile.Length; i++)
                {
                    if (breed.Profile[i] != userProfile[i])
                    {
                        exactMatch = false;
                        break;
                    }
                }
                if (exactMatch)
                {
                    lastRecommendedBreed = breed.Name;
                    MessageBox.Show("Your match: " + breed.Name);
                    learnMoreButton_Click.Visible = true;
                    return;
                }
            }

            // Find the closest breed if no exact match
            string closestBreed = null;
            double smallestDistance = double.MaxValue;

            foreach (var breed in breeds)
            {
                double distance = 0;
                for (int i = 0; i < userProfile.Length; i++)
                {
                    double diff = breed.Profile[i] - userProfile[i];
                    distance += diff * diff;
                }

                double meanDistance = distance / userProfile.Length;

                if (meanDistance < smallestDistance)
                {
                    smallestDistance = meanDistance;
                    closestBreed = breed.Name;
                }
            }
            lastRecommendedBreed = closestBreed ?? "Mixed Breed Dog";
            MessageBox.Show("Closest match: " + (closestBreed ?? "Mixed Breed Dog"));
            learnMoreButton_Click.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form infoForm = null;
            switch (lastRecommendedBreed)
            {
                case "Australian Cattle Dog":
                    infoForm = new Form3();
                    break;
                case "Australian Shepherd":
                    infoForm = new Form2();
                    break;
                case "Basset Hound":
                    infoForm = new Form4();
                    break;
                case "Beagle":
                    infoForm = new Form5();
                    break;
                case "Belgian Malinois":
                    infoForm = new Form6();
                    break;
                case "Bernese Mountain Dog":
                    infoForm = new Form7();
                    break;
                case "Bichon Frise":
                    infoForm = new Form8();
                    break;
                case "Border Collie":
                    infoForm = new Form9();
                    break;
                case "Boston Terrier":
                    infoForm = new Form10();
                    break;
                case "Boxer":
                    infoForm = new Form11();
                    break;
                case "Brittany":
                    infoForm = new Form12();
                    break;
                case "Bulldog":
                    infoForm = new Form13();
                    break;
                // Redirects user to a different page if the dog profile hasn't been created yet
                default:
                    infoForm = new Form15(); // fallback
                    break;
            }
            infoForm.Show();
            this.Hide();
            }

        private void sizeNumeric_ValueChanged(object sender, EventArgs e)
        {

        }

        private void energyNumeric_ValueChanged(object sender, EventArgs e)
        {

        }

        private void trainabilityNumeric_ValueChanged(object sender, EventArgs e)
        {

        }

        private void sheddingNumeric_ValueChanged(object sender, EventArgs e)
        {

        }

        private void friendlinessNumeric_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
