using Newtonsoft.Json;
using System;
using System.Net;
//using System.Net.Http;

using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using RestSharp;
using GMCLab_BL;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;

public class EligibilityService
{
    public string BaseUrl = "https://openjet.inhealth.ae/api/eligibilitycheck/";
    public string Authorization = Convert.ToString(ConfigurationManager.AppSettings["openjetkey"]); 
    EligibilityService_BL objEligibility = new EligibilityService_BL(ConfigurationManager.ConnectionStrings["ConnString"].ToString());
    public enum ServiceCategory
    {
        NewConsultation = 1,
        FollowUpConsultation = 2,
        DiagnosticTesting = 3,
        Physiotherapy = 4,
        DentalServices = 5,
        Pharmacy = 6,
        Homecare = 7,
        Rehabilitation = 8,
        InPatient = 9,
        Daycare = 10,
        Ultrasound = 11,
        TeleConsultation = 12,
        PCSP = 15,
        OtherOPServices = 16
    }

    public enum ConsultationCategory
    {
        Emergency = 1,
        Screening = 2,
        Referral = 3,
        Elective = 4,
        Vaccination = 5,
        Oncology = 6
    }

    public enum UltrasoundCategory
    {
        FirstTrimester = 9,
        SecondTrimester = 10,
        ThirdTrimester = 11
    }
    public enum EncounterType
    {
        Inpatient = 1,
        Outpatient = 2,
        WalkIn = 3
    }
    public EligibilityService()
    {
    }
    public PostEligibilityResponseDTO PostEligibilityRequest(EligibilityRequestDTO eligibilityRequestDTO, Method MethodType, long visitid, int encountertype, long pvrID)
    {
        String sResponse = "";
        string Weburl = "";
        PostEligibilityResponseDTO resp = new PostEligibilityResponseDTO();
        try
        {
            FillProtocol(BaseUrl);

            String StwWeburl = BaseUrl + "addeligibilityrequest";
            var client = new RestClient(StwWeburl);
            client.Timeout = -1;
            var request = new RestRequest(MethodType);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", Authorization);
            string body=string.Empty ;
            if (MethodType == Method.POST)
            {
                 body = JsonConvert.SerializeObject(eligibilityRequestDTO, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                }); ;
                request.AddParameter("application/json", body, ParameterType.RequestBody);
            }

            IRestResponse response = client.Execute(request);
            sResponse = response.Content;
            resp = JsonConvert.DeserializeObject<PostEligibilityResponseDTO>(sResponse);
            objEligibility.AddRequestAndResponse(eligibilityRequestDTO, visitid, encountertype, pvrID, body, response.ToString(),"POST");
            if (resp!=null && resp.status > 0 && resp.data != null)
            {
                objEligibility.AddEligibilityCheckingdataToPVR(resp.data.eligibilityId.Value, pvrID, visitid, encountertype);
                System.Threading.Thread.Sleep(10000);
                GetEligibilityResponseDTO getResponse = GetEligibilityRequest(resp.data.eligibilityId, eligibilityRequestDTO.facilityLicense, eligibilityRequestDTO, visitid);
             
                if (getResponse.status > 0)
                {
                    objEligibility.AddEligibilityDetails(getResponse, visitid, encountertype, Convert.ToInt32(eligibilityRequestDTO.serviceCategoryId), Convert.ToInt32(eligibilityRequestDTO.consultationCategoryId), Convert.ToInt32(eligibilityRequestDTO.ultrasoundCategoryId), eligibilityRequestDTO.cardNumber, false,pvrID);
                    //Insert the record in the table
                    //Response to the calling screen and take necessary action, allow billing
                    //if (objEligibility.CheckFeatureRequired(70) == 1)
                    //    CancelEligibilityRequest(resp.data.eligibilityId.Value.ToString(), Method.POST, visitid, 2);
                }
                else
                {
                    getResponse.data = new GetEligibilityDataDTO();
                    getResponse.data.eligibilityCheck = new GetEligibilityCheckDTO();
                    getResponse.data.eligibilityCheck.denial = new GetEligibilityDenialDTO();
                    getResponse.data.eligibilityCheck.clinician = new ClinicianDTO();
                    getResponse.data.eligibilityCheck.payer = new PayerDto();
                    getResponse.data.eligibilityCheck.eligibilityId = resp.data.eligibilityId;
                    getResponse.data.eligibilityCheck.denial.denialCode = "Failed";
                    getResponse.data.eligibilityCheck.result = false;
                    getResponse.data.eligibilityCheck.emiratesId = eligibilityRequestDTO.emiratesId;
                    getResponse.data.eligibilityCheck.clinician.licenseNo = eligibilityRequestDTO.clinicianLicense;
                    getResponse.data.eligibilityCheck.payer.payerId = eligibilityRequestDTO.payerId ?? 0;
                    getResponse.data.eligibilityCheck.transactionDate = DateTime.Now;

                    if (getResponse.errors.Length > 0)
                    {
                        resp.message = string.Join(",", getResponse.errors);

                    }
                    else
                    {
                        resp.message = "Eligiblity checking failed";
                    }
                    getResponse.data.eligibilityCheck.denial.denialReason = resp.message;
                    objEligibility.AddEligibilityDetails(getResponse, visitid, encountertype, Convert.ToInt32(eligibilityRequestDTO.serviceCategoryId), Convert.ToInt32(eligibilityRequestDTO.consultationCategoryId), Convert.ToInt32(eligibilityRequestDTO.ultrasoundCategoryId), eligibilityRequestDTO.cardNumber, false,pvrID);
                }
            }
            else
            {
                GetEligibilityResponseDTO getResponse = new GetEligibilityResponseDTO();
                getResponse.data = new GetEligibilityDataDTO();
                getResponse.data.eligibilityCheck = new GetEligibilityCheckDTO();
                getResponse.data.eligibilityCheck.denial = new GetEligibilityDenialDTO();
                getResponse.data.eligibilityCheck.clinician = new ClinicianDTO();
                getResponse.data.eligibilityCheck.payer = new PayerDto();
                getResponse.data.eligibilityCheck.eligibilityId = resp!=null?resp.data!=null? resp.data.eligibilityId??0:0:0;
                getResponse.data.eligibilityCheck.denial.denialCode = "Failed";
                getResponse.data.eligibilityCheck.result = false;
                getResponse.data.eligibilityCheck.emiratesId = eligibilityRequestDTO.emiratesId;
                getResponse.data.eligibilityCheck.clinician.licenseNo = eligibilityRequestDTO.clinicianLicense;
                getResponse.data.eligibilityCheck.payer.payerId = eligibilityRequestDTO.payerId ?? 0;
                getResponse.data.eligibilityCheck.transactionDate = DateTime.Now;
                getResponse.status = -3;

                if (resp!=null && resp.errors.Length > 0)
                {
                    resp.message = string.Join(",", resp.errors);
                }
                //else
                //{
                //    resp.message = "Eligiblity checking failed";
                //}
                getResponse.data.eligibilityCheck.denial.denialReason = resp!=null?resp.message:"Manual";
                objEligibility.AddEligibilityDetails(getResponse, visitid, encountertype, Convert.ToInt32(eligibilityRequestDTO.serviceCategoryId), Convert.ToInt32(eligibilityRequestDTO.consultationCategoryId), Convert.ToInt32(eligibilityRequestDTO.ultrasoundCategoryId), eligibilityRequestDTO.cardNumber, false, pvrID);
            }
            //  SaveTransactionToDB(RequestUrl, SerialObj, sResponse);


        }
        catch (Exception Ex)
        {
            throw Ex;

        }

        return resp;
    }

    private string GetRequest(RestRequest request, RestClient client)
    {
        var requestLog = new StringBuilder();
        var fullUri = client.BuildUri(request);
        requestLog.AppendLine(string.Format("{0} {1}  ", request.Method, fullUri));

        //// Headers
        //foreach (var header in request.Parameters.Where(p => p.Type == ParameterType.HttpHeader))
        //{
        //    requestLog.AppendLine(string.Format("{0}: {1}", header.Name, header.Value));
        //}

        // Query string (for reference)
        var queryParams = request.Parameters.Where(p => p.Type == ParameterType.QueryString);
        if (queryParams.Any())
        {
            requestLog.AppendLine();
            requestLog.AppendLine("Query Parameters:");
            foreach (var param in queryParams)
            {
                requestLog.AppendLine(string.Format("{0} = {1}", param.Name, param.Value));
            }
        }


        return requestLog.ToString();
    }
    public CancelEligibilityResponseDTO CancelEligibilityRequest(string ElibilityID, Method MethodType, long visitid, int encountertype )
    {
        String sResponse = "";
        string Weburl = "";
        CancelEligibilityResponseDTO resp = new CancelEligibilityResponseDTO();
        try
        {
            FillProtocol(BaseUrl);

            String StwWeburl = BaseUrl + "CancelEligibilityCheckRequest";
            var client = new RestClient(StwWeburl);
            client.Timeout = -1;
            var request = new RestRequest(MethodType);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", Authorization);

            if (MethodType == Method.POST)
            {
                request.Parameters.Add(new Parameter("eligibilityID", ElibilityID, ParameterType.GetOrPost));

            }

            IRestResponse response = client.Execute(request);
            sResponse = response.Content;
            resp = JsonConvert.DeserializeObject<CancelEligibilityResponseDTO>(sResponse);
            EligibilityRequestDTO eligibilityRequest = new EligibilityRequestDTO();
            objEligibility.AddRequestAndResponse(eligibilityRequest, visitid, 2, 0, ElibilityID.ToString(), sResponse.ToString(),"Cancel");
            if (resp.status > 0 && resp.data != null)
            {

                //  AddEligibilityDetails(resp, visitid, encountertype, Convert.ToInt32(eligibilityRequestDTO.serviceCategoryId), Convert.ToInt32(eligibilityRequestDTO.consultationCategoryId), Convert.ToInt32(eligibilityRequestDTO.ultrasoundCategoryId), eligibilityRequestDTO.cardNumber, false);
                objEligibility.CancelEligibility(ElibilityID, 2);
                //Insert the record in the table
                //Response to the calling screen and take necessary action, allow billing

            }
            else
            {

                if (resp!=null && resp.errors!=null && resp.errors.Length > 0)
                {
                    resp.data = new List<string>{"Cancel Request not succeeded" };
                }
                else
                {
                    resp.data = new List<string> { "Cancel Request not succeeded" };
                }
            }
            //  SaveTransactionToDB(RequestUrl, SerialObj, sResponse);


        }
        catch (Exception Ex)
        {
            throw Ex;

        }

        return resp;
    }


    private void FillProtocol(string Weburl)
    {
        if (Weburl.ToLower().StartsWith("https"))
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                                                    //| SecurityProtocolType.Tls11
                                                    //| SecurityProtocolType.Tls12
                                                    | SecurityProtocolType.Ssl3;
            System.Net.ServicePointManager.ServerCertificateValidationCallback =
               ((sender, certificate, chain, sslPolicyErrors) => true);
        }
    }

    public GetEligibilityResponseDTO GetEligibilityById(long? EligibilityId, string facilitylicense, EligibilityRequestDTO eligibilityRequestDTO, long visitid)
    {
        FillProtocol(BaseUrl);
        return GetEligibilityRequest(EligibilityId, facilitylicense, eligibilityRequestDTO, visitid);
    }
    public GetEligibilityResponseDTO GetEligibilityRequest(long? EligibilityId, string facilitylicense,EligibilityRequestDTO eligibilityRequestDTO,long visitid)
    {
        GetEligibilityResponseDTO response = null;
        try
        {
            String StwWeburl = BaseUrl + "geteligibilityrequestdetailsbyeligibilityId";
            var client = new RestClient(StwWeburl);
            client.Timeout = -1;
            var request = new RestRequest("GET");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", Authorization);

            request.Parameters.Add(new Parameter("eligibilityID", EligibilityId.ToString(), ParameterType.GetOrPost));
            request.Parameters.Add(new Parameter("facilityLicense", facilitylicense, ParameterType.GetOrPost));
            IRestResponse resp = client.Execute(request);
            objEligibility.AddRequestAndResponse(eligibilityRequestDTO, visitid, 2, 0, GetRequest(request, client), resp.ToString(),"GET");
            GetEligibilityResponseDTO respDTO = JsonConvert.DeserializeObject<GetEligibilityResponseDTO>(resp.Content);
            response = respDTO;
        }
        catch (Exception)
        {
            return null;
        }
        return response;
    }
    public class EligibilityResponse
    {
        public bool Success { get; set; }
        public string ResponseMessage { get; set; }
    }

}