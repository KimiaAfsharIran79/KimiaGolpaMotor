using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Services.Messages
{
    public interface IGetMessageRepository
    {
        string GetMessage(int sectionID, int messageID);
        string GetLogError(string ControllerName, string ActionName, int ID, string mesasage);
    }
}
