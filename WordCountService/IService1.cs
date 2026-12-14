using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

using System.ServiceModel;
namespace WordCount   // use whatever namespace this project is using
{
    [ServiceContract]
    public interface IService1
    {
        [OperationContract]
        string WordCount(string entered_text);
    }
}
