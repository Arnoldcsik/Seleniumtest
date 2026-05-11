using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Threading;
using OpenQA.Selenium.Support.UI;


namespace UrlapTest

{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            var options = new ChromeOptions();
            options.AddArgument("start-maximized"); // Böngésző maximalizálása
            IWebDriver driver = new ChromeDriver(options);

            try
            {
                driver.Navigate().GoToUrl("http://localhost/urlap.html");
                //inputboxokhoz mind a 3
                var nameInput = driver.FindElement(By.Id("name"));
                nameInput.SendKeys("Teszt Elek");

                var emailInput = driver.FindElement(By.Id("email"));
                emailInput.SendKeys("Tesztelek@gmail.com");

                var passwordInput = driver.FindElement(By.Id("password"));
                passwordInput.SendKeys("Valami123");

                //Nem (radio button) mező
                var genderInput = driver.FindElement(By.Id("female"));
                genderInput.Click();

                //Feliratkozás (checkbox) kitöltése
                var subInput = driver.FindElement(By.Id("subscribe"));
                subInput.Click();


                //Ország (combobox) mező kitöltése
                var countryDropdown = driver.FindElement(By.Id("country"));
                SelectElement select = new SelectElement(countryDropdown);

                //Kiválasztás value alapján
                //select.SelectByValue("DE");
                select.SelectByText("Németország");

                //Születési dátum (date) mező kitöltése
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("document.getElementById('birthdate').value='1990-05-15';");

                //Profilkép feltöltése (file dialog) mező kitöltése
                var fileInput = driver.FindElement(By.Id("upload"));

                //fájl feltöltése (teljes elérési út!)
                fileInput.SendKeys(@"C:\Users\Asus2026\Downloads\IOS.pdf");

                //Üzenet (textarea) mező kitöltése
                var messageInput = driver.FindElement(By.Id("message"));
                messageInput.SendKeys("Üzenet első sora \r\nÜzenet második sora");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba történt: " + ex.Message);
            }
            finally
            { 
                //böngésző bezárása
                //driver.Quit();
            }
        }
    }
}
