using BancoFront.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace BancoFront.Controllers
{
    public class BancoController: Controller
    {
        
            string apiKey = ConfigurationManager.AppSettings["api"];
        private readonly HttpClient _httpClient;


        public BancoController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public BancoController()
        {
            _httpClient = new HttpClient();
        }


        public async Task<ActionResult> ObtenerClientePorIdentificacion(string identificacion)
        {
            var url = apiKey + "/ObtenerClientePorIdentificacion?identificacion=" + identificacion;

            HttpResponseMessage response =  await _httpClient.GetAsync(url);

            if(response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var clienteUsuario = JsonConvert.DeserializeObject<ClienteCuenta>(json);

                return Json(new
                {
                    success = true,
                    clienteCuenta = clienteUsuario
                }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new
                {
                    success = false,
                    mensaje = "No se encontraron datos"
                }, JsonRequestBehavior.AllowGet);
            }
        }


        public async Task<ActionResult> InsertarTransaccion(int cuentaId, string tipoTransaccion, decimal monto, string descripcion)
        {
            try
            {
                var url = apiKey + "InsertarTransaccion";

                var data = new
                {
                    cuentaId = cuentaId,
                    tipoTransaccion = tipoTransaccion,
                    monto = monto,
                    descripcion = descripcion
                };

                var json = JsonConvert.SerializeObject(data);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(url, content);

                var resultado = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var res = JsonConvert.DeserializeObject<dynamic>(resultado);

                    return Json(new
                    {
                        success = true,
                        saldoAnterior = res.saldoAnterior,
                        saldoNuevo = res.saldoNuevo
                    });
                }

                return Json(new
                {
                    success = false,
                    mensaje = resultado
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    mensaje = ex.Message
                });
            }
        }


    }
}


