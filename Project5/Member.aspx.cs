using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using System.Net.Http;

namespace WebApplicationStopWords
{
    public partial class Member : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //cookie checker for member
            if (Request.Cookies["UserInfo"] != null) //find if cookie
            {
                string role = Request.Cookies["UserInfo"]["Role"];

                if (role == "admin") //if member cookie
                {
                    Response.Redirect("Admin.aspx");
                }

                else if (role == "staff")//if logged in as staff
                {
                    Response.Redirect("Staff.aspx");
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadMemberStocks();
            }
        }

        private double GetCurrentPrice(string ticker)
        {
            try
            {
                Project5.stockPriceService.ServiceClient client = new Project5.stockPriceService.ServiceClient();
                return client.GetStockPrice(ticker);
            }
            catch
            {
                return 0.00; // fallback if service fails
            }
        }

        private string GetAnalystConsensus(string ticker)
        {
            try
            {
                Project5.stockAdviceService.ServiceClient client = new Project5.stockAdviceService.ServiceClient();
                return client.GetStockAdvice(ticker);
            }
            catch
            {
                return "Error"; // fallback if service fails
            }
            
        }

        // Load stocks from XML or wherever
        protected void LoadMemberStocks()
        {
            try
            {
                if (Request.Cookies["UserInfo"] == null)
                {
                    lblStatus.Text = "Error: User not logged in.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                string username = Request.Cookies["UserInfo"]["Username"];
                if (string.IsNullOrEmpty(username))
                {
                    lblStatus.Text = "Error: Username missing in cookie.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                string xmlPath = Server.MapPath("~/App_Data/stockData.xml");

                if (!System.IO.File.Exists(xmlPath))
                {
                    // If no data yet, show empty grid
                    gvOwnedStocks.DataSource = null;
                    gvOwnedStocks.DataBind();
                    return;
                }

                XDocument doc = XDocument.Load(xmlPath);

                XElement member = doc.Root.Elements("Member")
                    .FirstOrDefault(m => m.Attribute("username")?.Value == username);

                if (member == null)
                {
                    gvOwnedStocks.DataSource = null;
                    gvOwnedStocks.DataBind();
                    return;
                }

                string currentCurrency = Application["currCurrency"] as string ?? "USD";
                var usdRates = Application["usdRates"] as Dictionary<string, double>;

                // Safety fallback
                double conversionRate = 1.0;
                if (usdRates != null && usdRates.ContainsKey(currentCurrency))
                {
                    conversionRate = usdRates[currentCurrency];
                }

                // Build a list of stocks for GridView
                var stocks = member.Elements("Stock")
                    .Select(s => new
                    {
                        Ticker = s.Attribute("ticker")?.Value,
                        BuyPrice = double.Parse(s.Attribute("buyPrice")?.Value ?? "0.00") * conversionRate,
                        CurrentPrice = GetCurrentPrice(s.Attribute("ticker")?.Value) * conversionRate,
                        AnalystConsensus = GetAnalystConsensus(s.Attribute("ticker")?.Value)
                    })
                    .ToList();

                gvOwnedStocks.DataSource = stocks;
                gvOwnedStocks.DataBind();
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
                lblStatus.ForeColor = System.Drawing.Color.Red;
            }
        }

        // Handle adding a new stock
        protected void btnAddStock_Click(object sender, EventArgs e)
        {
            try
            {
                //Read username from cookie
                if (Request.Cookies["UserInfo"] == null)
                {
                    lblStatus.Text = "Error: User not logged in.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                string username = Request.Cookies["UserInfo"]["Username"];
                if (string.IsNullOrEmpty(username))
                {
                    lblStatus.Text = "Error: Username missing in cookie.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                string ticker = txtAddTicker.Text.Trim().ToUpper();
                string buyPriceInput = txtAddPrice.Text.Trim();

                if (string.IsNullOrEmpty(ticker))
                {
                    lblStatus.Text = "Error: Please enter a stock ticker.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                double buyPrice;

                //Fetch current price here
                if (string.IsNullOrEmpty(buyPriceInput))
                {
                    Project5.stockPriceService.ServiceClient client = new Project5.stockPriceService.ServiceClient();
                    buyPrice = client.GetStockPrice(ticker);     
                }
                else
                {
                    buyPrice = double.Parse(buyPriceInput);
                }

                string xmlPath = Server.MapPath("~/App_Data/stockData.xml");
                XDocument doc;

                if (System.IO.File.Exists(xmlPath))
                {
                    doc = XDocument.Load(xmlPath);
                }
                else
                {
                    doc = new XDocument(new XElement("Members"));
                }

                //Find or create the Member node
                XElement member = doc.Root.Elements("Member")
                    .FirstOrDefault(m => m.Attribute("username")?.Value == username);

                if (member == null)
                {
                    member = new XElement("Member", new XAttribute("username", username));
                    doc.Root.Add(member);
                }

                //Check if the stock already exists
                bool alreadyOwned = member.Elements("Stock")
                    .Any(s => s.Attribute("ticker")?.Value == ticker);

                if (alreadyOwned)
                {
                    lblStatus.Text = "You already own this stock.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                //Add the stock
                member.Add(new XElement("Stock",
                    new XAttribute("ticker", ticker),
                    new XAttribute("buyPrice", buyPrice.ToString("F2"))
                ));

                //Save changes
                doc.Save(xmlPath);

                //Reload the GridView
                LoadMemberStocks();

                lblStatus.Text = $"{ticker} added successfully.";
                lblStatus.ForeColor = System.Drawing.Color.Green;

                //Clear input boxes
                txtAddTicker.Text = "";
                txtAddPrice.Text = "";
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
                lblStatus.ForeColor = System.Drawing.Color.Red;
            }
        }

        // Handle removing a stock
        protected void btnRemoveStock_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if the user is logged in
                if (Request.Cookies["UserInfo"] == null)
                {
                    lblStatus.Text = "Error: User not logged in.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                string username = Request.Cookies["UserInfo"]["Username"];
                if (string.IsNullOrEmpty(username))
                {
                    lblStatus.Text = "Error: Username missing in cookie.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                string tickerToRemove = txtRemoveTicker.Text.Trim().ToUpper();

                if (string.IsNullOrEmpty(tickerToRemove))
                {
                    lblStatus.Text = "Error: Please enter a stock ticker to remove.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                string xmlPath = Server.MapPath("~/App_Data/stockData.xml");
                if (!System.IO.File.Exists(xmlPath))
                {
                    lblStatus.Text = "No stock data file found.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                XDocument doc = XDocument.Load(xmlPath);

                // Find the member
                XElement member = doc.Root.Elements("Member")
                    .FirstOrDefault(m => m.Attribute("username")?.Value == username);

                if (member == null)
                {
                    lblStatus.Text = "Member not found.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                // Find the stock
                XElement stockToRemove = member.Elements("Stock")
                    .FirstOrDefault(s => s.Attribute("ticker")?.Value == tickerToRemove);

                if (stockToRemove == null)
                {
                    lblStatus.Text = "Stock not found.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                // Remove the stock
                stockToRemove.Remove();
                doc.Save(xmlPath);

                // Reload the GridView
                LoadMemberStocks();

                lblStatus.Text = $"{tickerToRemove} removed successfully.";
                lblStatus.ForeColor = System.Drawing.Color.Green;

                // Clear input
                txtRemoveTicker.Text = "";
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
                lblStatus.ForeColor = System.Drawing.Color.Red;
            }
        }

        // Handle setting currency preference
        protected void btnSetCurrency_Click(object sender, EventArgs e)
        {
            string selectedCurrency = ddlCurrency.SelectedValue;
            Application["currCurrency"] = selectedCurrency;
            lblStatus.Text = "Currency updated to " + selectedCurrency;
            lblStatus.ForeColor = System.Drawing.Color.Green;

            LoadMemberStocks();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            
            //this button redirects to default AND gets rid of cookies
            
            HttpCookie userCookie = HttpContext.Current.Request.Cookies["UserInfo"];
            if (userCookie != null)
            {
                userCookie.Expires = DateTime.Now.AddMinutes(-1); // Expire the cookie immediately
                HttpContext.Current.Response.Cookies.Add(userCookie); // Or use Delete() if available
            }

            Response.Redirect("default.aspx");
        }


        protected void Button2_Click(object sender, EventArgs e)
        {
            //this button redirects to default
            Response.Redirect("Default.aspx");
        }
    }
}