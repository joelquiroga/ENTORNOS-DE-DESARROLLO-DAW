using BankAccountNS;
using Microsoft.VisualStudio.TestTools.UnitTesting;
// unit test code using System;
using System;
namespace BankTests
{
    [TestClass]
    public class BankAccountTests
    {
        //unit test method
        [TestMethod]

        public void Debit_WithValidAmount_UpdatesBalance()
        {
            // preparación del caso de prueba
            double beginningBalance = 11.99; 
            double debitAmount = 4.55; 
            double expected = 7.44;
            BankAccount account = new BankAccount("Mr. Bryan Walton", beginningBalance);
            // acción a probar
            account.Debit(debitAmount);
            // afirmación de la prueba (valor esperado Vs. Valor obtenido)
            double actual = account.Balance;
            Assert.AreEqual(expected, actual, 0.001, "Account not debited correctly");
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Debit_WhenBankAccountIsFrezee_ShouldThrowException()
        {
            // preparación del caso de prueba
            double beginningBalance = 11.99;
            double debitAmount = -100.00;
            BankAccount account = new BankAccount("Mr. Bryan Walton", beginningBalance);
            account.FreezeAccount();
            // acción a probar
            account.Debit(debitAmount);
        }
    }

}