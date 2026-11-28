using System;
using System.Collections.Generic;
using System.Text;

namespace Aufgabe_WinForm.Helper
{
    internal static class ErrorMessageHelper
    {
        internal static void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
