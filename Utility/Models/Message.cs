using System.Collections.Generic;

namespace Utility.Models
{
    public enum MessageTypes
    {
        None = 0,
        Success = 1,
        Warning = 2,
        Error = 3,
        Information = 4,
    }

    public class Message
    {
        public string CurrentMessage { get; set; }
        public MessageTypes MessageType { get; set; }
        public List<string> MessageList { get; set; }
        public string RedirectUrl { get; set; }

        public Message()
        {
            CurrentMessage = string.Empty;
            MessageType = MessageTypes.None;
            MessageList = new List<string>();
            RedirectUrl = string.Empty;
        }
    }

    public class SetMessages
    {
        public static Message SetSuccessMessage(string message = "Data has been saved", List<string> lst = null)
        {
            var ret = new Message();

            ret.CurrentMessage = message;
            ret.MessageType = MessageTypes.Success;
            if (lst != null)
            {
                ret.MessageList = lst;
            }

            return ret;
        }


        public static Message SetUpdateMessage(string message = "Data has been Updated", List<string> lst = null)
        {
            var ret = new Message();
            ret.CurrentMessage = message;
            ret.MessageType = MessageTypes.Success;
            if (lst != null)
            {
                ret.MessageList = lst;
            }

            return ret;
        }





        public static Message SetErrorMessage(string message = "An error Occurred", List<string> lst = null)
        {
            var ret = new Message();

            ret.CurrentMessage = message;
            ret.MessageType = MessageTypes.Error;
            if (lst != null)
            {
                ret.MessageList = lst;
            }

            return ret;
        }

        public static Message SetWarningMessage(string message = "An error Occurred", List<string> lst = null)
        {
            var ret = new Message();

            ret.CurrentMessage = message;
            ret.MessageType = MessageTypes.Warning;
            if (lst != null)
            {
                ret.MessageList = lst;
            }

            return ret;
        }

        public static Message SetInformationMessage(string message = "Information", List<string> lst = null)
        {
            var ret = new Message();

            ret.CurrentMessage = message;
            ret.MessageType = MessageTypes.Information;
            if (lst != null)
            {
                ret.MessageList = lst;
            }

            return ret;
        }

        public static Message SetNoPermissionMessage(string message = "You don't have any permission on this screen.", List<string> lst = null)
        {
            var ret = new Message();

            ret.CurrentMessage = message;
            ret.MessageType = MessageTypes.Information;
            if (lst != null)
            {
                ret.MessageList = lst;
            }

            return ret;
        }

        public static Message SetNoAddPermissionMessage(string message = "You don't have add permission on this screen.", List<string> lst = null)
        {
            var ret = new Message();

            ret.CurrentMessage = message;
            ret.MessageType = MessageTypes.Information;
            if (lst != null)
            {
                ret.MessageList = lst;
            }

            return ret;
        }

        public static Message SetNoModifyPermissionMessage(string message = "You don't have modify permission on this screen.", List<string> lst = null)
        {
            var ret = new Message();

            ret.CurrentMessage = message;
            ret.MessageType = MessageTypes.Information;
            if (lst != null)
            {
                ret.MessageList = lst;
            }

            return ret;
        }

        public static Message SetNoDeletePermissionMessage(string message = "You don't have delete permission on this screen.", List<string> lst = null)
        {
            var ret = new Message();

            ret.CurrentMessage = message;
            ret.MessageType = MessageTypes.Information;
            if (lst != null)
            {
                ret.MessageList = lst;
            }

            return ret;
        }
    }
}
