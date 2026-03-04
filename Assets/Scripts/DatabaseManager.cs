using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.UI;
using System.Data;
using Mono.Data.Sqlite;
using System.IO;
using System;
using UnityEngine.Networking;
using UnityEngine.Rendering;

public class DatabaseManager : MonoBehaviour
{

    public Text viewName, viewDescription, viewCost, viewQuantity, viewFilename;
    public RawImage viewImage;

    string dbFilename = "demonInventory.db";

    string dbDestination;

    public int currentFigure = 0;

    public int numberOfFigures;

    public List<List<string>> figureList = new List<List<string>>();


    public InputField updateName, updateDescription, updateCost, updateQuantity;

 
    
    public RawImage updateImage;

    public GameObject noDataPanelUpdate;

    public GameObject inventoryHolder;

    public GameObject contentHolder;


    public Text confirmOrder;

    string placedOrder;


    string screenShotURL = "http://unityjumpstart.com/phpform/OrderProcess.php";

    public InputField buyerName, buyerAddress, buyerCity, buyerState, buyerZip, buyerEmail;

    public GameObject noDataPanelConfirm;

    public Transform thankYou;


    public GameObject noDataPanelPurchase;

    public Transform confirm;



    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(RunDbCode(dbFilename));

        
    }

    IEnumerator RunDbCode (string fileName)
    {
        dbDestination = Path.Combine(Application.persistentDataPath, "data");

        dbDestination = Path.Combine(dbDestination, fileName);


        if(!File.Exists(dbDestination))
        {
            string dbStreamingAssest = Path.Combine(Application.streamingAssetsPath, fileName);

            byte[] results;

            if(dbStreamingAssest.Contains("://") || dbStreamingAssest.Contains(":///")) 
            {
                WWW www = new WWW(dbStreamingAssest);
                yield return www;
                results = www.bytes;

            }
            else
            {
                results = File.ReadAllBytes(dbStreamingAssest);
            }

            Debug.Log("Loaded db file");

            if(!Directory.Exists(Path.GetDirectoryName(dbDestination)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(dbDestination));
            }

            File.WriteAllBytes(dbDestination, results);

            Debug.Log("Copied db file");
        }

        try
        {
            Debug.Log("DB Path: " + dbDestination.Replace("/", "\\"));

            dbDestination = "URI=file:" + dbDestination;

            SqliteConnection connection = new SqliteConnection(dbDestination);

            connection.Open();

            IDbCommand cmnd_read = connection.CreateCommand();

            IDataReader reader;

            string query1 = " SELECT COUNT (*) FROM Slayers";

            cmnd_read.CommandText = query1;

            reader = cmnd_read.ExecuteReader();

            while (reader.Read())
            {
                numberOfFigures = int.Parse(reader[0].ToString());

            }

            reader.Close();

            string query2 = "SELECT * FROM Slayers";

            cmnd_read.CommandText = query2; 

            reader = cmnd_read.ExecuteReader();

            while(reader.Read())
            {
                List<string> tempList = new List<string>();

                tempList.Add(reader[0].ToString());

                tempList.Add(reader[1].ToString());

                tempList.Add(reader[2].ToString());

                tempList.Add(reader[3].ToString());

                tempList.Add(reader[4].ToString());

                figureList.Add(tempList);

            }

            connection.Close();

        }
        catch (Exception e)
        {
            Debug.Log("Failed: " + e.Message);

        }

        DrawFiguresOnScreen();
        LoadInventory();
    }

    void DrawFiguresOnScreen()
    {
        viewName.text = figureList[currentFigure][0].ToString();

        updateName.text = figureList[currentFigure][0].ToString();

        viewDescription.text = "Description: " + figureList[currentFigure][1].ToString();

        updateDescription.text = figureList[currentFigure][1].ToString();

        viewCost.text = "Cost: " + figureList[currentFigure][2].ToString();

        updateCost.text = figureList[currentFigure][2].ToString();

        viewQuantity.text = "Quantity: " + figureList[currentFigure][3].ToString();

        updateQuantity.text = figureList[currentFigure][3].ToString();

        //viewFilename.text = "Filename: " + figureList[currentFigure][4].ToString();

        string filePath = Application.streamingAssetsPath + "/" + figureList[currentFigure][4].ToString();

        WWW www = new WWW(filePath);

        while (!www.isDone)
        { }

        viewImage.texture = www.texture;

        updateImage.texture = www.texture;

    }

    public void NextFigure()
    {
        currentFigure++;

        if(currentFigure > (figureList.Count - 1))
        {
            currentFigure = 0;
        }

        DrawFiguresOnScreen();

    }

    public void PreviousFigure()
    {
        currentFigure--;

        if (currentFigure < 0)
        {
           currentFigure =figureList.Count - 1;

           
        }
            DrawFiguresOnScreen();
    }

    public void UpdateSingleFigure()
    {
        if (string.IsNullOrWhiteSpace(updateName.text) || string.IsNullOrWhiteSpace(updateDescription.text) ||
            string.IsNullOrWhiteSpace(updateCost.text) || string.IsNullOrWhiteSpace(updateQuantity.text))
        {
            noDataPanelUpdate.SetActive(true);

            return;

        }


        SqliteConnection connection = new SqliteConnection(dbDestination);

        connection.Open();

        IDbCommand command = connection.CreateCommand();

        command.CommandText = "UPDATE Slayers set Name = " + "\"" + updateName.text + "\"" +
           ", Description = " + "\"" + updateDescription.text + "\"" +
           ", Cost = " + "\"" + updateCost.text + "\"" +
           ", Quantity = " + "\"" + updateQuantity.text + "\"" +
           " WHERE NAME = " + "\"" + figureList[currentFigure][0].ToString() + "\"";

        command.ExecuteNonQuery();

        connection.Close();

        figureList = new List<List<string>>();

        GameObject[] inventoryItems = GameObject.FindGameObjectsWithTag("Inventory Item");

        foreach (GameObject gameObject in inventoryItems)
        {
            Destroy(gameObject);
        }

        StartCoroutine(RunDbCode(dbFilename));

        //DrawFiguresOnScreen();

    }

    public void ClosePanelUpdate()
    {
        noDataPanelUpdate.SetActive(false);
    }

    void LoadInventory()
    {
        for (int i = 0; i < figureList.Count; i++)
        {
            GameObject temp = Instantiate(inventoryHolder);

            temp.transform.SetParent(contentHolder.transform, false);

            temp.transform.Find("Text-Name").GetComponent<Text>().text = "Name: " + figureList[i][0].ToString();

            List<string> m_DropOptions = new List<string>();

            temp.transform.Find("Text-Description").GetComponent<Text>().text = "Description: " + figureList[i][1].ToString();

            temp.transform.Find("Text-Cost").GetComponent<Text>().text = "Cost: " + figureList[i][2].ToString();

            temp.transform.Find("Dropdown-Quantity").GetComponent<Dropdown>().ClearOptions();

            for (int j = 0; j <= int.Parse(figureList[i][3]); j++)
            {
                m_DropOptions.Add(j.ToString());
            }
            
            temp.transform.Find("Dropdown-Quantity").GetComponent<Dropdown>().AddOptions(m_DropOptions);

            string filePath = Application.streamingAssetsPath + "/" + figureList[i][4].ToString();

            WWW www = new WWW(filePath);
            while (!www.isDone)
            { }

            temp.transform.Find("RawImage-Picture").GetComponent<RawImage>().texture = www.texture;
        }
    }


    public void TotalOrder()
    {
        GameObject[] inventoryItems = GameObject.FindGameObjectsWithTag("Inventory Item");

        string tempOrder = "Shirt Order Information" + "\n";

        float orderSubtotal = 0.0f;

        float orderTax = .0825f;

        float orderTotal = 0.0f;

        foreach (GameObject gameObject in inventoryItems)
        {
            int tempQuantity = gameObject.transform.Find("Dropdown-Quantity").GetComponent<Dropdown>().value;

            if (tempQuantity > 0)
            {
                tempOrder += "\n";

                tempOrder += gameObject.transform.Find("Text-Name").GetComponent<Text>().text;

                tempOrder += "\n";


                tempOrder += "Quanity: " + tempQuantity + "\n";
                


                int tempTotalFigures = tempQuantity;

                string tempCostOfFigure = gameObject.transform.Find("Text-Cost").GetComponent<Text>().text;

                tempCostOfFigure = tempCostOfFigure.Replace("Cost: ", "");

                float tempFigureSubtotal = (tempTotalFigures * float.Parse(tempCostOfFigure));

                orderSubtotal += tempFigureSubtotal;

                tempOrder += "Figure Subtotal: " + tempTotalFigures + " x " + tempCostOfFigure + " = " + tempFigureSubtotal;

                tempOrder += "\n";

            }

        }

        tempOrder += "\n";

        tempOrder += "Order Subtotal: " + orderSubtotal.ToString(".00"); 

        tempOrder += "\n";


        float tempTax = orderSubtotal * orderTax;

        tempOrder += "Order Tax: " + tempTax.ToString(".00");

        tempOrder += "\n";

        orderTotal = orderSubtotal + tempTax;

        tempOrder += "Order Total: " + orderTotal.ToString(".00");

        if (orderTotal <= 0.0f)
        {
            noDataPanelPurchase.SetActive(true);

            return;
        }

        confirmOrder.text = tempOrder;

        placedOrder = tempOrder;

        GameObject.Find("Camera Anchor").GetComponent<CameraMove>().SetAnchor(confirm);

    }

    public void PlaceOrder()
    {

        if (string.IsNullOrWhiteSpace(buyerName.text) ||
            string.IsNullOrWhiteSpace(buyerAddress.text) ||
            string.IsNullOrWhiteSpace(buyerCity.text) ||
            string.IsNullOrWhiteSpace(buyerState.text) ||
            string.IsNullOrWhiteSpace(buyerZip.text) ||
            string.IsNullOrWhiteSpace(buyerEmail.text))
        {
            noDataPanelConfirm.SetActive(true);

            return;
        }
        else
        {
            GameObject.Find("Camera Anchor").GetComponent<CameraMove>().SetAnchor(thankYou);
        }


            GameObject[] inventoryItems = GameObject.FindGameObjectsWithTag("Inventory Item");

        for (int i = 0; i < inventoryItems.Length; i++)
        {
            int tempQuantity = inventoryItems[i].gameObject.transform.Find("Dropdown-Quantity").GetComponent<Dropdown>().value;

            int dbQuantity = int.Parse(figureList[i][3]);

            int newQuantity;

            if (tempQuantity > 0)
            {
                newQuantity = dbQuantity - tempQuantity;
            }
            else
            {
                newQuantity = dbQuantity;
            }


                SqliteConnection connection = new SqliteConnection(dbDestination);

            connection.Open();

            IDbCommand command = connection.CreateCommand();

            command.CommandText = "UPDATE Slayers set Quantity = " + "\"" + newQuantity + "\"" +
                "WHERE NAME = " + "\"" + figureList[i][3].ToString() + "\"";

            command.ExecuteNonQuery();

            connection.Close();

        }

        figureList = new List<List<string>>();

        foreach (GameObject gameObject in inventoryItems)
        {
            Destroy(gameObject);
        }

        StartCoroutine(RunDbCode(dbFilename));

        //DrawFiguresOnScreen();

       

        //LoadInventory();

        placedOrder = placedOrder.Replace("\n", "<br>");

        screenShotURL += "?order=" + placedOrder;

        screenShotURL += "&name=" + buyerName.text;

        screenShotURL += "&address=" + buyerAddress.text;

        screenShotURL += "&city=" + buyerCity.text;

        screenShotURL += "&state=" + buyerState.text;

        screenShotURL += "&zip=" + buyerZip.text;

        screenShotURL += "&email=" + buyerEmail.text;

        Application.OpenURL(screenShotURL);

        screenShotURL = "http://unityjumpstart.com/phpform/OrderProcess.php";

        buyerName.text = "";
        buyerAddress.text = "";
        buyerCity.text = "";
        buyerState.text = "";
        buyerZip.text = "";
        buyerEmail.text = "";

    }

    public void ClosePanelConfirm()
    {
        noDataPanelConfirm.SetActive(false);
    }

    public void ClosePanelPurchase()
    {
        noDataPanelConfirm.SetActive(false);
    }



}
