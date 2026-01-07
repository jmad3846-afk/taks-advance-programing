using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using wherer_house_managment_system.Interfaces;

namespace wherer_house_managment_system.Services
{
    public class PaymentService : IPayment
    {
        // Implementing the Interface method
        public bool ProcessPayment(decimal amount)
        {
            try
            {
                if (amount <= 0)
                {
                    MessageBox.Show("Invalid amount. Payment failed.");
                    return false;
                }

                // Simulate payment processing logic
                // In a real scenario, integrate with Stripe or PayPal API here

                DialogResult result = MessageBox.Show(
                    $"Processing payment of {amount:C}...\nConfirm Transaction?",
                    "Payment Gateway",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    return true; // Payment Successful
                }

                return false; // User cancelled
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Payment Error: {ex.Message}");
                return false;
            }
        }
    }
}
