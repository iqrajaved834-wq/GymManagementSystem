using System;
using System.Data;
using GymManagementSystem.DL;
using GymManagementSystem.Models;

namespace GymManagementSystem.BL
{
    public class ExpenseBL
    {
        public static bool AddExpense(ExpenseModel e)
        {
            if (string.IsNullOrWhiteSpace(e.ExpenseType)) return false;
            if (e.Amount <= 0) return false;
            return ExpenseDL.AddExpense(e);
        }

        public static DataTable GetAllExpenses() => ExpenseDL.GetAllExpenses();

        public static bool UpdateExpense(ExpenseModel e)
        {
            if (e.ExpenseID <= 0) return false;
            if (string.IsNullOrWhiteSpace(e.ExpenseType)) return false;
            if (e.Amount <= 0) return false;
            return ExpenseDL.UpdateExpense(e);
        }

        public static bool DeleteExpense(int id)
        {
            if (id <= 0) return false;
            return ExpenseDL.DeleteExpense(id);
        }

        public static DataTable SearchByType(string type) => ExpenseDL.SearchByType(type);
        public static DataTable SearchByDate(DateTime date) => ExpenseDL.SearchByDate(date);
        public static decimal GetTotalExpenses() => ExpenseDL.GetTotalExpenses();
        public static decimal GetMonthlyExpenses() => ExpenseDL.GetMonthlyExpenses();
    }
}