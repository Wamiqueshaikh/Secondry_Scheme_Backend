using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;

using Microsoft.AspNetCore.Mvc;
using Aspnetcorewebapi.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Aspnetcorewebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GetSalesDataController : ControllerBase
    {
        SQLHelper sh = null;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public static IConfiguration Configuration;
        public GetSalesDataController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _hostingEnvironment = hostingEnvironment;
            Configuration = configuration;
        }
        [HttpGet]
         public async Task<ActionResult<List<SalesInvoice>>> GetSalesInvoice()
       // public async Task<ActionResult<List<InvoiceDetails>>> GetSalesInvoice()
        {
            SQLHelper sh = new SQLHelper(Configuration);
            List<SalesInvoice> objList=new List<SalesInvoice>();
            SalesInvoice objData = new SalesInvoice();
            //List<InvoiceDetails> objList = new List<InvoiceDetails>();
          //  InvoiceDetails objData = new InvoiceDetails();
            try
            {
                objList = await sh.FillSalesInvoiseList();
            }
        
            catch (Exception ex)
            {
                objData.ErrorCode = "400";
                objData.ErrorMessage= "Error Occured.";
                objList.Add(objData);
                return BadRequest(objList);
            }
            return objList;
        }
    }
}
