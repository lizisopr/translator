using System;

namespace translator.Exceptions
{
    //momxmareblis araswori informaciis shemtxvevashi agdebs errors
    public class InvalidCredentialsException : LinguaException
    {
        public InvalidCredentialsException() : base("Invalid username or password.")
        {
        }
    }
}