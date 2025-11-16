using FORMSAPI.Entidades;
using FORMSAPI.Interfaces;
using FORMSAPI.Servicos;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace FORMSAPI.Metodos
{
    public class Pedido : IPedidos
    {
        public async Task<bool> Apagar(int codigo)
        {
            using (var client = new HttpClient())
            {
                AutorizacaoAPI.GetHeaderTokenAuthorization(client);

                var response = await client.DeleteAsync($"https://cnxekgxhbtpimcibnlxm.supabase.co/rest/v1/Cliente?Codigo=eq.{codigo}");
                var responseText = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }

        }
        public async Task<bool> Atualizar(PedidoEntidade pedido, int codigo)
        {
            using (var client = new HttpClient())
            {
                AutorizacaoAPI.GetHeaderTokenAuthorization(client);

                var content = new StringContent(JsonConvert.SerializeObject(pedido), Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"https://cnxekgxhbtpimcibnlxm.supabase.co/rest/v1/Cliente?Codigo=eq.{codigo}", content);
                var responseText = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }


        public async Task<PedidoEntidade> BuscarPorId(int codigo)
        {

            using (var client = new HttpClient())
            {
                AutorizacaoAPI.GetHeaderTokenAuthorization(client);


                using (var response = await client.GetAsync($"https://cnxekgxhbtpimcibnlxm.supabase.co/rest/v1/Cliente?Codigo=eq.{codigo}"))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        JsonSerializerOptions options = new JsonSerializerOptions
                        {
                            IncludeFields = true,
                            PropertyNameCaseInsensitive = true
                        };


                        PedidoEntidade pedidos = JsonSerializer.Deserialize<PedidoEntidade>(content, options);
                        return pedidos;
                    }
                    else
                    {
                        throw new Exception("Não foi " +
                            "possível obter o Pedido: " + response.StatusCode);
                    }


                }


                return null;

            }
        }

        public async Task<bool> Incluir(PedidoEntidade pedido)
        {


            using (var client = new HttpClient())
            {
                AutorizacaoAPI.GetHeaderTokenAuthorization(client);

                var content = new StringContent(JsonConvert.SerializeObject(pedido), Encoding.UTF8, "application/json");

                var response = await client.PostAsync("https://cnxekgxhbtpimcibnlxm.supabase.co/rest/v1/Cliente", content);
                var responseText = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    return false;
                }


            }



        }

        public async Task<List<PedidoEntidade>> Todos()
        {

            using (var client = new HttpClient())
            {
                AutorizacaoAPI.GetHeaderTokenAuthorization(client);


                using (var response = await client.GetAsync($"https://cnxekgxhbtpimcibnlxm.supabase.co/rest/v1/Cliente"))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();


                        JsonSerializerOptions options = new JsonSerializerOptions
                        {
                            IncludeFields = true,
                            PropertyNameCaseInsensitive = true
                        };


                        List<PedidoEntidade> pedidos = JsonSerializer.Deserialize<List<PedidoEntidade>>(content, options);
                        return pedidos;
                    }
                    else
                    {
                        throw new Exception("Não foi possível obter o Cliente: " + response.StatusCode);
                    }


                }


                return null;

            }
        }


    }
    }
