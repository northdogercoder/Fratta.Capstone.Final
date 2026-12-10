using System;
using System.Collections.Generic;
using System.Text;

namespace UserCommunications
{
    public class InputOutput
    {
        public InputOutput()
        {
        }

        public void displayMessage(String message)
        {
            Console.WriteLine(message);
        }

        public String obtainInput(String message)
        {
            Console.Write(message + ":  ");
            return Console.ReadLine();
        }

    }
}
