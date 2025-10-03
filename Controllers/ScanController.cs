using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Http;
using Jmcareadmin.Service;
using Jmcareadmin.Models;
using System.Threading.Tasks;
using System.Security.Claims;
using System.Web.Http.Cors;
using Jmcareadmin.Service;

namespace Jmcareadmin.Controllers
{
    //[Authorize]
    [EnableCorsAttribute("*", "*", "*")]
    public class ScanController : ApiController
    {
        ScanService scanService = new ScanService();

        [HttpGet]
        [ActionName("getaja")]
        public async Task<String> getaja()
        {
            return await scanService.getaja();
        }
       
        //[HttpPost]
        //[ActionName("cekscan")]
        //public async Task<List<CekscanRespon>> cekscan(CekscanRequest req)
        //{
        //    return await scanService.cekScan(req);
        //}

        //[HttpPost]
        //[ActionName("detailscan")]
        //public async Task<List<DetailRespon>> getDetail(DetailRequest req)
        //{
        //    return await scanService.getDetail(req);
        //}

        //[HttpPost]
        //[ActionName("listbarcode")]
        //public async Task<List<ListbarcodeRespon>> getHeader(ListbarcodeRequest req)
        //{
        //    return await scanService.getHeader(req);
        //}

        //[HttpPost]
        //[ActionName("searchbarcode")]
        //public async Task<List<SearchbarcodeRespon>> searchBarcode(SearchbarcodeRequest request)
        //{
        //    return await scanService.searchBarcodeHeader(request);
        //}

        //[HttpPost]
        //[ActionName("submitdetail")]
        //public async Task<BaseRespon> submitDetail(SubmitdetailRequest request)
        //{
        //    return await scanService.submitDetail(request);
        //}
    }
}