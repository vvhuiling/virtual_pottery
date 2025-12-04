using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.UI;

public class PotteryTest : MonoBehaviour
{
    [SerializeField]
    private Pottery pottery = null;
    [SerializeField]
    private Material shapMaterial = null;
    [SerializeField]
    private Material bakeMaterial = null;
    [SerializeField]
    private Toggle OnShapMaterial = null;
    [Space]
    [SerializeField]
    private Toggle OnCamera = null;
    [SerializeField]
    private Toggle OnShapop = null;
    [SerializeField]
    private Toggle OnSmooth = null;

    private void Awake()
    {
        pottery.theMaterial = shapMaterial;

        OnShapMaterial.onValueChanged.AddListener(x =>
        {
            if (x)
            {
                pottery.theMaterial = shapMaterial;
                GetComponent<SelfRoute>().Speed = 720f;
                OnShapop.isOn = true;
            }
            else
            {
                pottery.theMaterial = bakeMaterial;
                GetComponent<SelfRoute>().Speed = 5f;
                OnCamera.isOn = true;
            }
        });

        OnCamera.onValueChanged.AddListener(x =>
        {
            if (x)
                pottery.theOperator = Pottery.PotteryOperation.Camera;
        });
        OnShapop.onValueChanged.AddListener(x =>
        {
            if (x)
            {
                pottery.theOperator = Pottery.PotteryOperation.Shaping;
                OnShapMaterial.SetIsOnWithoutNotify(true);
            }
        });
        OnSmooth.onValueChanged.AddListener(x =>
        {
            if (x)
            {
                pottery.theOperator = Pottery.PotteryOperation.Smoothing;
                OnShapMaterial.SetIsOnWithoutNotify(true);
            }
        });
    }


    public void CreateNew()
    {
        if (pottery.IsChanged)
        {
            MessageBox.Confirm("This edit has not been saved, do you want to continue?", "Are You Sure?", x =>
            {
                if (x)
                    pottery.CreateNew();
            });
        }
        else
            pottery.CreateNew();
    }

    public void SaveAs()
    {
        if (pottery.IsEmpty)
            MessageBox.Alert("The save operation cannot be completed because you have not yet created or loaded one.", "Sorry!");
        else
        {
            MessageBox.Prompt("Please enter the save path.", "Need a path for save", x =>
            {
                string result = pottery.SaveTo(x);
                if (result == null)
                    MessageBox.Alert("The file has been saved successfully", "Success");
                else
                    MessageBox.Alert(result, "Error!");
            });
        }
    }

    public void LoadFrom()
    {
        if (pottery.IsChanged)
        {
            MessageBox.Confirm("This edit has not been saved, do you want to continue?", "Are You Sure?", x =>
            {
                if (x)
                    PromptAndLoad();
            });
        }
        else
        {
            PromptAndLoad();
        }
    }

    private void PromptAndLoad()
    {
        MessageBox.Prompt("Enter the path and name of the file you want to load.", "Need filename for load", x =>
        {
            if ((!string.IsNullOrWhiteSpace(x)) && File.Exists(x))
                pottery.LoadFromFile(x);
            else
                MessageBox.Alert("The file you entered does not exist.","File not found");
        });
    }
}
