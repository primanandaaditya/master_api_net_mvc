using Jmcareadmin.Helper;
using Jmcareadmin.Models;
using Jmcareadmin.Models.FAQ;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Jmcareadmin.Service
{
    public class FAQService
    {
        
        public async Task<BaseRespon<List<FAQRespon>>> getFAQ(FAQRequest request)
        {
            var hasil = new BaseRespon<List<FAQRespon>>();
            hasil.payload = new List<FAQRespon>();
            FAQRespon respon;
            try
            {
                using (SqlConnection kon = new SqlConnection(Konstan.koneksiJMCare))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_FAQ_Get", kon))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@search_mode", request.search_mode);
                        cmd.Parameters.AddWithValue("@keyword", request.keyword);
                        await kon.OpenAsync();
                        SqlDataReader rider = await cmd.ExecuteReaderAsync();
                        while (await rider.ReadAsync())
                        {
                            respon = new FAQRespon
                            {
                                id = Fungsi.safetyReaderNullInt(rider, "id"),
                                pertanyaan = Fungsi.safetyReaderNullString(rider, "pertanyaan"),
                                jawaban = Fungsi.safetyReaderNullString(rider, "jawaban"),
                                active = Fungsi.safetyReaderNullString(rider, "active"),
                                create_date = Fungsi.safetyReaderNullString(rider, "create_date"),
                                create_by = Fungsi.safetyReaderNullString(rider, "create_by")
                            };
                            hasil.payload.Add(respon);
                        }
                        rider.Close();
                        kon.Close();
                    }
                }
                hasil.isSuccess = true;
                hasil.message = "";
                hasil.information = new List<string>();
                return hasil;
            }
            catch (SqlException e)
            {
                hasil.isSuccess = false;
                hasil.message = e.Message;
                hasil.information = new List<string>();
                return hasil;
            }
            
        }

        //public async Task<BaseRespon> submitDetail(SubmitdetailRequest request)
        //{
        //    var hasil = new BaseRespon();
        //    try
        //    {
        //        using (SqlConnection kon = new SqlConnection(Konstan.koneksiMobileScan))
        //        {
        //            using (SqlCommand cmd = new SqlCommand("barcode_update_barcode_detil", kon))
        //            {
        //                cmd.CommandType = System.Data.CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@BRANCH_ID", request.BranchId);
        //                cmd.Parameters.AddWithValue("@AGRMNT_ID", request.AgrmntId);
        //                cmd.Parameters.AddWithValue("@STATUS", request.Status);
        //                cmd.Parameters.AddWithValue("@CekDN", request.CekDN);
        //                cmd.Parameters.AddWithValue("@CekLP", request.CekLP);
        //                cmd.Parameters.AddWithValue("@CekNR", request.CekNR);
        //                cmd.Parameters.AddWithValue("@CekNM", request.CekNM);
        //                cmd.Parameters.AddWithValue("@CekCO", request.CekCO);
        //                cmd.Parameters.AddWithValue("@CekON", request.CekON);
        //                cmd.Parameters.AddWithValue("@CekBPKB", request.CekBPKB);
        //                cmd.Parameters.AddWithValue("@CekBA", request.CekBA);
        //                cmd.Parameters.AddWithValue("@CekKTP", request.CekKTP);
        //                cmd.Parameters.AddWithValue("@CekFAK", request.CekFAK);
        //                cmd.Parameters.AddWithValue("@CekKWI", request.CekKWI);
        //                cmd.Parameters.AddWithValue("@CekFO", request.CekFO);
        //                cmd.Parameters.AddWithValue("@CekSTNK", request.CekSTNK);
        //                cmd.Parameters.AddWithValue("@CekInvoice", request.CekInvoice);
        //                cmd.Parameters.AddWithValue("@CekSerial1", request.CekSerial1);
        //                cmd.Parameters.AddWithValue("@CekSerial2", request.CekSerial2);
        //                cmd.Parameters.AddWithValue("@CekInvoiceAsli", request.CekInvoiceAsli);
        //                cmd.Parameters.AddWithValue("@Tgl", request.Tgl);
        //                cmd.Parameters.Add("@HSL", SqlDbType.VarChar, 15).Direction = ParameterDirection.Output;

        //                await kon.OpenAsync();
        //                await cmd.ExecuteNonQueryAsync();
        //                string hsl = Convert.ToString(cmd.Parameters["@HSL"].Value);
        //                kon.Close();

        //                hasil.Code = "200";
        //                hasil.Status = Konstan.tag_sukses;
        //                hasil.Response = hsl;
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        hasil.Code = "100";
        //        hasil.Status = Konstan.tag_gagal;
        //        hasil.Response = e.Message;
        //    }

        //    return hasil;
        //}

        //public async Task<List<SearchbarcodeRespon>> searchBarcodeHeader(SearchbarcodeRequest request)
        //{
        //    var hasil = new List<SearchbarcodeRespon>();
        //    SearchbarcodeRespon respon;
        //    using (SqlConnection kon = new SqlConnection(Konstan.koneksiMobileScan))
        //    {
        //        using (SqlCommand cmd = new SqlCommand("barcode_search_barcode_header", kon))
        //        {
        //            cmd.CommandType = System.Data.CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@BRANCH_ID", request.branchid);
        //            cmd.Parameters.AddWithValue("@KET", request.ket);
        //            await kon.OpenAsync();
        //            SqlDataReader rider = await cmd.ExecuteReaderAsync();
        //            while (await rider.ReadAsync())
        //            {
        //                respon = new SearchbarcodeRespon
        //                {
        //                    AppNo = Convert.ToString(rider["AppNo"]),
        //                    AgrmntNo = Convert.ToString(rider["AgrmntNo"]),
        //                    BatchBarcode = Convert.ToString(rider["BatchBarcode"]),
        //                    CreateDate = Convert.ToString(rider["CreateDate"]),
        //                    CreateBy = Convert.ToString(rider["CreateBy"]),
        //                    JmlAsset = Convert.ToInt64(rider["JmlAsset"]),
        //                    JmlScan = Convert.ToInt64(rider["JmlScan"]),
        //                    Selisih = Convert.ToInt64(rider["Selisih"])
        //                };
        //                hasil.Add(respon);
        //            }
        //            rider.Close();
        //            kon.Close();
        //        }
        //    }
        //    return hasil;
        //}

        //public async Task< List<ListbarcodeRespon>> getHeader(ListbarcodeRequest req)
        //{
        //    List<ListbarcodeRespon> hasil = new List<ListbarcodeRespon>();
        //    ListbarcodeRespon respon;

        //    using (SqlConnection kon = new SqlConnection(Konstan.koneksiMobileScan))
        //    {
        //        using (SqlCommand cmd = new SqlCommand("barcode_get_barcode_header", kon))
        //        {
        //            cmd.CommandType = System.Data.CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@BRANCH_ID", req.branch);
        //            cmd.Parameters.AddWithValue("@PAGE", req.page);

        //            await kon.OpenAsync();
        //            SqlDataReader rider = await cmd.ExecuteReaderAsync();

        //            while (await rider.ReadAsync())
        //            {
        //                respon = new ListbarcodeRespon
        //                {
        //                    AppNo = rider["AppNo"].ToString(),
        //                    AgrmntNo = rider["AgrmntNo"].ToString(),
        //                    BatchBarcode = rider["BatchBarcode"].ToString(),
        //                    CreateDate = rider["CreateDate"].ToString(),
        //                    CreateBy = rider["CreateBy"].ToString(),
        //                    JmlAsset = Convert.ToInt32(rider["JmlAsset"]),
        //                    JmlScan = Convert.ToInt32(rider["jmlscan"]),
        //                    Selisih = Convert.ToInt32(rider["Selisih"]),
        //                    Urut = Convert.ToInt32(rider["Urut"]),
        //                    Total = Convert.ToDecimal(rider["Total"])
        //                };
        //                hasil.Add(respon);
        //            }
        //            rider.Close();
        //            kon.Close();
        //        }
        //    }
        //    return hasil;
        //}

        //public async Task<List<DetailRespon>> getDetail(DetailRequest req)
        //{
        //    DetailRespon detailRespon;
        //    var hasil = new List<DetailRespon>();

        //    using (SqlConnection kon = new SqlConnection(Konstan.koneksiMobileScan))
        //    {
        //        using (SqlCommand cmd = new SqlCommand("barcode_get_detil_scan", kon))
        //        {
        //            cmd.CommandType = System.Data.CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@BatchBarcode", req.nobatch);

        //            await kon.OpenAsync();
        //            SqlDataReader rider = await cmd.ExecuteReaderAsync();
        //            while (await rider.ReadAsync())
        //            {
        //                detailRespon = new DetailRespon();
        //                detailRespon.Ket = Convert.ToString(rider["Ket"]);
        //                detailRespon.AssetDocName = Convert.ToString(rider["AssetDocName"]);
        //                detailRespon.AgrmntId = Convert.ToString(rider["AgrmntId"]);
        //                detailRespon.AppNo = Convert.ToString(rider["AppNo"]);
        //                detailRespon.DocumentNo = Convert.ToString(rider["DocumentNo"]);
        //                detailRespon.LisencePlate = Convert.ToString(rider["LisencePlate"]);
        //                detailRespon.NomorRangka = Convert.ToString(rider["NomorRangka"]);
        //                detailRespon.NomorMesin = Convert.ToString(rider["NomorMesin"]);
        //                detailRespon.Color = Convert.ToString(rider["Color"]);
        //                detailRespon.OwnerName = Convert.ToString(rider["OwnerName"]);
        //                detailRespon.Status = Convert.ToString(rider["Status"]);
        //                detailRespon.CekDocumentNo = Convert.ToBoolean(rider["CekDocumentNo"]);
        //                detailRespon.CekLisencePlate = Convert.ToBoolean(rider["CekLisencePlate"]);
        //                detailRespon.CekNomorRangka = Convert.ToBoolean(rider["CekNomorRangka"]);
        //                detailRespon.CekNomorMesin = Convert.ToBoolean(rider["CekNomorMesin"]);
        //                detailRespon.CekColor = Convert.ToBoolean(rider["CekColor"]);
        //                detailRespon.CekOwnerName = Convert.ToBoolean(rider["CekOwnerName"]);
        //                detailRespon.CekBpkb = Convert.ToBoolean(rider["CekBpkb"]);
        //                detailRespon.CekBlokirAset = Convert.ToBoolean(rider["CekBlokirAset"]);
        //                detailRespon.CekFcKtp = Convert.ToBoolean(rider["CekFcKtp"]);
        //                detailRespon.CekFaktur = Convert.ToBoolean(rider["CekFaktur"]);
        //                detailRespon.CekKwitansi = Convert.ToBoolean(rider["CekKwitansi"]);
        //                detailRespon.CekForm = Convert.ToBoolean(rider["CekForm"]);
        //                detailRespon.CekFcStnk = Convert.ToBoolean(rider["CekFcStnk"]);
        //                detailRespon.CekInvoice = Convert.ToBoolean(rider["CekInvoice"]);
        //                detailRespon.CekSerial1 = Convert.ToBoolean(rider["CekSerial1"]);
        //                detailRespon.CekSerial2 = Convert.ToBoolean(rider["CekSerial2"]);
        //                detailRespon.CekInvoiceAsli = Convert.ToBoolean(rider["CekInvoiceAsli"]);
        //                hasil.Add(detailRespon);
        //            }
        //            rider.Close();
        //            kon.Close();
        //        }
        //    }
        //    return hasil;
        //}

        //public async Task<List<CekscanRespon>> cekScan(CekscanRequest req)
        //{
        //    var hasil = new List<CekscanRespon>();
        //    CekscanRespon cekscanRespon;

        //    using (SqlConnection kon = new SqlConnection(Konstan.koneksiMobileScan))
        //    {
        //        using (SqlCommand cmd = new SqlCommand("barcode_get_cek_scan", kon))
        //        {
        //            cmd.CommandType = System.Data.CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@APP_NO", req.appno);
        //            cmd.Parameters.AddWithValue("@BRANCH_ID", req.branchid);
        //            cmd.Parameters.AddWithValue("@USR_BY", req.usrby);
        //            await kon.OpenAsync();
        //            SqlDataReader rider = await cmd.ExecuteReaderAsync();
        //            while (await rider.ReadAsync())
        //            {
        //                cekscanRespon = new CekscanRespon();
        //                cekscanRespon.Ket = Convert.ToString(rider["Ket"]);
        //                cekscanRespon.AssetDocName = Convert.ToString(rider["AssetDocName"]);
        //                cekscanRespon.AgrmntId = Convert.ToString(rider["AgrmntId"]);
        //                cekscanRespon.AppNo = Convert.ToString(rider["AppNo"]);
        //                cekscanRespon.DocumentNo = Convert.ToString(rider["DocumentNo"]);
        //                cekscanRespon.LisencePlate = Convert.ToString(rider["LisencePlate"]);
        //                cekscanRespon.NomorRangka = Convert.ToString(rider["NomorRangka"]);
        //                cekscanRespon.NomorMesin = Convert.ToString(rider["NomorMesin"]);
        //                cekscanRespon.Color = Convert.ToString(rider["Color"]);
        //                cekscanRespon.OwnerName = Convert.ToString(rider["OwnerName"]);
        //                cekscanRespon.Status = Convert.ToString(rider["Status"]);
        //                cekscanRespon.CekDocumentNo = rider["CekDocumentNo"];
        //                cekscanRespon.CekLisencePlate = rider["CekLisencePlate"];
        //                cekscanRespon.CekNomorRangka = rider["CekNomorRangka"];
        //                cekscanRespon.CekNomorMesin = rider["CekNomorMesin"];
        //                cekscanRespon.CekColor = rider["CekColor"];
        //                cekscanRespon.CekOwnerName = rider["CekOwnerName"];
        //                cekscanRespon.CekBpkb = rider["CekBpkb"];
        //                cekscanRespon.CekBlokirAset = rider["CekBlokirAset"];
        //                cekscanRespon.CekFcKtp = rider["CekFcKtp"];
        //                cekscanRespon.CekFaktur = rider["CekFaktur"];
        //                cekscanRespon.CekKwitansi = rider["CekKwitansi"];
        //                cekscanRespon.CekForm = rider["CekForm"];
        //                cekscanRespon.CekFcStnk = rider["CekFcStnk"];
        //                cekscanRespon.CekInvoice = rider["CekInvoice"];
        //                cekscanRespon.CekSerial1 = rider["CekSerial1"];
        //                cekscanRespon.CekSerial2 = rider["CekSerial2"];
        //                cekscanRespon.CekInvoiceAsli = rider["CekInvoiceAsli"];
        //                hasil.Add(cekscanRespon);
        //            }

        //            rider.Close();
        //            kon.Close();
        //        }
        //    }
        //    return hasil;
        //}

    }
}