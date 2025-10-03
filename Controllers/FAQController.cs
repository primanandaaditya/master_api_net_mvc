using Jmcareadmin.Models;
using Jmcareadmin.Models.FAQ;
using Jmcareadmin.Service;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace Jmcareadmin.Controllers
{
    public class FAQController : ApiController
    {

        FAQService service = new FAQService();

        [HttpPost]
        [ActionName("get_faq")]
        public async Task<BaseRespon<List<FAQRespon>>> get_faq([FromBody] FAQRequest request)
        {
            return await service.getFAQ(request);
        }
    }
}