using System;

namespace week_5
{
    public class BankAccount
    {
        private readonly string accountNumber;
        private double balance;

        public string AccountNumber => accountNumber;

        public double Balance
        {
            get => balance;
            private set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Balance), "Balance must be greater than zero.");
                balance = value;
            }
        }

        public BankAccount(string accountNumber, double initialBalance)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                throw new ArgumentException("Account number must be provided.", nameof(accountNumber));

            this.accountNumber = accountNumber;
            Balance = initialBalance; // validated by property setter
        }

        public void Deposit(double amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Deposit amount must be greater than zero.");

            // safe to assign because result will be > 0
            Balance = Balance + amount;
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal amount must be greater than zero.");

            if (amount >= Balance)
                throw new InvalidOperationException("Withdrawal would leave the account with zero or negative balance.");

            Balance = Balance - amount;
        }
    }
}