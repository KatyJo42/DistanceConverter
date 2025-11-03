using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DistanceConverter.Views;

public partial class WeightPage : ContentPage
{
    double KeyValue = 0;
    double dbl_k2o = 3.280839895;
    double dbl_k2g = 39.37007874;
    double dbl_k2p = 0.00062137119;
    double dbl_k2k = 1;
    
    public WeightPage()
    {
        InitializeComponent();
        Title = "Weight Converter";

        ToolbarItem tbi = new ToolbarItem();
        tbi.Text = "About";
        this.ToolbarItems.Add(tbi);
        tbi.Clicked += delegate
        {
            Navigation.PushAsync(new AboutPage());
        };
    }

private void Clear_OnClicked(object sender, EventArgs e)
    {
        txtKilograms.Text = "";
        txtOunces.Text = "";
        txtGrams.Text = "";
        txtPounds.Text = "";
       
    }
    
    private void Convert_OnClicked(object sender, EventArgs e)
    {
        txtKilograms.Text = (KeyValue * dbl_k2k).ToString("g9");
        txtGrams.Text = (KeyValue * dbl_k2g).ToString("g9");
        txtPounds.Text = (KeyValue * dbl_k2p).ToString("g9");
        txtOunces.Text = (KeyValue * dbl_k2o).ToString("g9");
       
    }
    private void TxtKilograms_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        double dblNumber;
        var isValid = Double.TryParse(txtKilograms.Text, out dblNumber);
        if (isValid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_k2k;
        }
        else
        {
            KeyValue = 0;
        };
    }


    private void TxtPounds_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        double dblNumber;
        var isValid = Double.TryParse(txtPounds.Text, out dblNumber);
        if (isValid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_k2p;
        }
        else
        {
            KeyValue = 0;
        };
    }

    private void TxtGrams_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        double dblNumber;
        var isValid = Double.TryParse(txtGrams.Text, out dblNumber);
        if (isValid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_k2g;
        }
        else
        {
            KeyValue = 0;
        };
    }

    private void TxtOunces_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        double dblNumber;
        var isValid = Double.TryParse(txtOunces.Text, out dblNumber);
        if (isValid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_k2o;
        }
        else
        {
            KeyValue = 0;
        };
    }

    
}