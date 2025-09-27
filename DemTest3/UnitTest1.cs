using Microsoft.VisualStudio.TestTools.UnitTesting;
using DemEx3;
using System;

namespace DemTest3
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void RegisterValidData1()
        {
            var registration = new UserRegistration();

            string username = "Username";
            string password = "Password123!";
            string email = "username@example.com";

            bool result = registration.RegisterUser(username, password, email);

            Assert.IsTrue(result, "Ожидаемый результат true т.к. все данные успешно введены");
        }

        [TestMethod]
        public void RegisterValidData2()
        {
            var registration = new UserRegistration();

            string username = "Username2";
            string password = "fhFhkfuI234:!";
            string email = "username2@gmail.com";

            bool result = registration.RegisterUser(username, password, email);

            Assert.IsTrue(result, "Ожидаемый результат true т.к. все данные успешно введены");
        }

        [TestMethod]
        public void RegisterLongUsername()
        {
            var registration = new UserRegistration();

            string username = "Useruseruseruseruseruseruseruseruseruseruseruseruseruseruseruseruseruser";
            string password = "Password213!";
            string email = "email@example.com";

            bool result = registration.RegisterUser(username, password, email);

            Assert.IsFalse(result, "Ожидаемый результат false, т.к. username длиннее 30 символов");
        }

        [TestMethod]
        public void RegisterShortPassword()
        {
            var registration = new UserRegistration();

            string username = "username23";
            string password = "pass!s";
            string email = "user@example.com";

            bool result = registration.RegisterUser(username, password, email);

            Assert.IsFalse(result, "Ожидаемый результат false, т.к. маленький пароль");
        }

        [TestMethod]
        public void RegisterInvalidEmail()
        {
            var registration = new UserRegistration();

            string username = "Username";
            string password = "Password123!";
            string email = "emalgnmail.com";

            bool result = registration.RegisterUser(username, password, email);

            Assert.IsFalse(result, "Ожидаемый результат false, т.к. некорректный email");
        }

        [TestMethod]
        public void RegisterPasswordNoSymbol()
        {
            var registration = new UserRegistration();

            string username = "Username";
            string password = "Password123";
            string email = "user@example.com";

            bool result = registration.RegisterUser(username, password, email);

            Assert.IsFalse(result, "Ожидаемый результат false, т.к. пароль без спец символа");
        }

        [TestMethod]
        public void RegisterPasswordNoUpperRegister()
        {
            var registration = new UserRegistration();

            string username = "Username";
            string password = "password123!!";
            string email = "user@mail.com";

            bool result = registration.RegisterUser(username, password, email);

            Assert.IsFalse(result, "Ожидаемый результат false, т.к. пароль без заглавных букв");
        }

        [TestMethod]
        public void RegisterPasswordNullUsername()
        {
            var registration = new UserRegistration();

            string username = null;
            string password = "Password!";
            string email = "user@mail.com";

            bool result = registration.RegisterUser(username, password, email);

            Assert.IsFalse(result, "Ожидаемый результат false, т.к. username - null");
        }
    }
}
