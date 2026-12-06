
using System;
using System.Collections.Generic;

namespace sheep.Models
{
    public class FinancialViewModel
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public decimal TotalSales { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal EstimatedProfit => TotalSales - TotalExpenses;

        public decimal TotalReceived { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal OpeningBalance { get; set; }

        public decimal CashBalance =>
            OpeningBalance + TotalReceived - TotalPaid;

        public List<FinancialTransactionViewModel> Transactions { get; set; }
            = new List<FinancialTransactionViewModel>();
    }

    public class FinancialTransactionViewModel
    {
        public DateTime Date { get; set; }
        public string Type { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Amount { get; set; }
        public string Status { get; set; } = "";
    }
}
