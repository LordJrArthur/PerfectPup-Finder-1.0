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
    public partial class Form14 : Form
    {
        private Dictionary<string, string> hybridBreeds = new Dictionary<string, string>
{
    { "Labrador Retriever × Poodle", "Labradoodle" },
    { "Labrador Retriever × Golden Retriever", "Goldador" },
    { "Labrador Retriever × Cocker Spaniel", "Spanador" },
    { "Labrador Retriever × Cavalier King Charles Spaniel", "Labalier" },
    { "Labrador Retriever × Mini Schnauzer", "Labraschnauzer" },
    { "Labrador Retriever × Australian Shepherd", "Aussiedor" },
    { "Labrador Retriever × Mini American Shepherd", "Mini American Lab" },
    { "Labrador Retriever × Border Collie", "Borador" },
    { "Labrador Retriever × Vizsla", "Vizslador" },
    { "Golden Retriever × Poodle", "Goldendoodle" },
    { "Golden Retriever × Cocker Spaniel", "Golden Cocker Retriever" },
    { "Golden Retriever × Cavalier King Charles Spaniel", "Golden Cavalier" },
    { "Golden Retriever × Mini Schnauzer", "Golden Schnauztriever" },
    { "Golden Retriever × Australian Shepherd", "Aussie Golden" },
    { "Golden Retriever × Mini American Shepherd", "Golden Mini American" },
    { "Golden Retriever × Border Collie", "Golden Collie" },
    { "Golden Retriever × Vizsla", "Golden Vizsla" },
    { "Cocker Spaniel × Poodle", "Cockapoo" },
    { "Cocker Spaniel × Cavalier King Charles Spaniel", "Cockerlier" },
    { "Cocker Spaniel × Mini Schnauzer", "Schnocker" },
    { "Cocker Spaniel × Australian Shepherd", "Aussie Spaniel" },
    { "Cocker Spaniel × Mini American Shepherd", "Mini American Spaniel" },
    { "Cocker Spaniel × Border Collie", "Collie Spaniel" },
    { "Cocker Spaniel × Vizsla", "Cockzsla" },
    { "Cavalier King Charles Spaniel × Poodle", "Cavapoo" },
    { "Cavalier King Charles Spaniel × Mini Schnauzer", "Cavashnauzer" },
    { "Cavalier King Charles Spaniel × Australian Shepherd", "Aussie Cavalier" },
    { "Cavalier King Charles Spaniel × Mini American Shepherd", "Mini American Cavalier" },
    { "Cavalier King Charles Spaniel × Border Collie", "Border Cavalier" },
    { "Cavalier King Charles Spaniel × Vizsla", "Cavzla" },
    { "Mini Schnauzer × Poodle", "Schnoodle" },
    { "Mini Schnauzer × Australian Shepherd", "Aussie Schnauzer" },
    { "Mini Schnauzer × Mini American Shepherd", "Mini American Schnauzer" },
    { "Mini Schnauzer × Border Collie", "Border Schnauzer" },
    { "Mini Schnauzer × Vizsla", "Schnauzla" },
    { "Australian Shepherd × Poodle", "Aussiepoo" },
    { "Mini American Shepherd × Poodle", "Mini American Aussiepoo" },
    { "Border Collie × Poodle", "Bordoodle" },
    { "Vizsla × Poodle", "Vizsladoodle" },
    { "Australian Shepherd × Mini American Shepherd", "Aussie American Shepherd" },
    { "Australian Shepherd × Border Collie", "Aussie Collie" },
    { "Australian Shepherd × Vizsla", "Aussie Vizsla" },
    { "Mini American Shepherd × Border Collie", "Mini American Collie" },
    { "Vizsla × Mini American Shepherd", "Vizsla Mini American" },
    { "Vizsla × Border Collie", "Vizslie" }
};
        public Form14()
        {
            InitializeComponent();
        }

    

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 newForm = new Form1();

            // Show the new form
            newForm.Show();
            this.Hide();
            // Optionally, hide or close the current form
            // this.Hide(); // Hides Form1
            // this.Close(); // Closes Form1
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        

        private void Form14_Load(object sender, EventArgs e)
        {

        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            {
                string breed1 = comboBox1.SelectedItem.ToString();
                string breed2 = comboBox2.SelectedItem.ToString();

                string hybrid = GetHybridBreed(breed1, breed2);

                MessageBox.Show(hybrid);
            }
        }
            // This method returns the hybrid breed name
public string GetHybridBreed(string breed1, string breed2)
        {
            if (string.IsNullOrWhiteSpace(breed1) || string.IsNullOrWhiteSpace(breed2))
                return "";

            if (breed1 == breed2)
                return breed1; // Pure breed selected

            // Create both combinations
            string combo1 = $"{breed1} × {breed2}";
            string combo2 = $"{breed2} × {breed1}";

            if (hybridBreeds.ContainsKey(combo1))
                return hybridBreeds[combo1];

            if (hybridBreeds.ContainsKey(combo2))
                return hybridBreeds[combo2];

            // If not found, return the raw combo
            return $"{breed1} × {breed2}";
            
        }
    }
}
