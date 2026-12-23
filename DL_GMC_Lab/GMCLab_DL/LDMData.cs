using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace GMCCabri_DL
{
    public class LDMData
    {
        public LDMData() { }

        public Int64 ORA_LDM_REQUESTID { get; set; }
        public string P_PATIENT_NO { get; set; }
        public Int64 P_PATIENT_FILE_NO { get; set; }
        public Int64 P_VISIT_NO { get; set; }/*barcode No*/
        public string P_FIRST_NAME { get; set; }
        public string P_MIDDLE_NAME { get; set; }
        public string P_LAST_NAME { get; set; }
        public DateTime P_DATE_OF_BIRTH { get; set; }
        public int P_GENDER { get; set; }
        public DateTime P_REQUEST_DATE { get; set; }
        public int P_LOCATION_ID { get; set; }
        public string P_REF_DOCTOR { get; set; }
        public string P_TEL_NO { get; set; }
        public short P_URGENT { get; set; }
        public int P_DEAL_TYPE { get; set; }
        public int P_PRICE_LIST { get; set; }

        //public int P_PAYMENT_METHOD = 1{ get; set; }
        public string P_INSURANCE_CARD_NO { get; set; }
        public DateTime? P_INSURANCE_CARD_EXPIRY_DATE { get; set; }
        public string P_CLAIM_NO { get; set; }

        public string P_TRFNO { get; set; }
        public string P_COMMENTS { get; set; }
        public string P_HASANAID { get; set; }
        public string P_PIDNO { get; set; }

        public string P_EMAILID { get; set; }
        public string P_EMIRATESID { get; set; }
        public string P_DOCTMOBILENO { get; set; }
        public string P_NATIONALITYCODE { get; set; }
        public string P_PASSPORTNO { get; set; }
        public DataTable dtOracleLDM { get; set; }
    }
}
