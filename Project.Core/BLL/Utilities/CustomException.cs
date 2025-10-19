using System;

namespace Project.Core.BLL.Utilities
{
    [Serializable]
    public class CustomException : Exception
    {
        public string ErrorMessage { get { return base.Message; } }

        public CustomException(string message) : base(message) { }
    }
}
