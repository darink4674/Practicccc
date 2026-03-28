using Practicccc.Conn;
using System.Linq;

namespace Practicccc.Conn
{
    public partial class Partners
    {
        public string SizeDiscount
        {
            get
            {
                decimal? sum = Request.Sum(x => x.TotalAmountReq);
                if (sum > 10000 && sum < 50000)
                    return "5%";
                else if (sum >= 50000 && sum < 300000)
                    return "10%";
                else if (sum >= 300000)
                    return "15%";
                else
                    return null;
            }
        }
    }
}