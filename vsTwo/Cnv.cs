namespace AE.AE_zaIrg
{
    /// <summary>
    /// Conversion Action BO for IGF.CNV
    /// </summary>

    public sealed class CreateAct : Fast.ggBom.ggBomBas
    {
        private readonly AE_zaIrgDta mDta = new();

        #region Execute
        /// <summary>
        /// Conversion Action
        /// </summary>
        /// <param name="pi64CsCaseKey">CaseKey</param>
        /// <param name="plngCustomerKeyJurisdiction">Customer Key Jurisdiction</param>
        /// <param name="pstrcsintergovtype">Intergov type</param>
        /// <param name="pstrExternalId">External Id</param>
        /// <param name="pstrRequestType">Request Type</param>
        /// <param name="pstrOriginalRequestType">Original Request Type</param>
        /// <param name="pstrStateCode">State Code</param>
        /// <param name="pstrCountryCode">Country Code</param>
        /// <param name="pstrLocalCode">Local Code</param>
        /// <param name="pstrLastUpdated">Last Updated Date</param>
        /// <param name="pvntForms">Forms</param>

        public void Execute(long pi64CsCaseKey,
                            int plngCustomerKeyJurisdiction,
                            string pstrcsintergovtype,
                            string pstrExternalId,
                            string pstrRequestType,
                            string pstrOriginalRequestType,
                            string pstrStateCode,
                            string pstrCountryCode,
                            string pstrLocalCode,
                            string pstrLastUpdated,
                            object pvntForms)
        {
            Stage = "Validate Parameters";
            if (pi64CsCaseKey == 0)
                throw new Exception("Error retrieving caseKey");

            Stage = "Get Case Info";
            ggFdaCls fdaCaseDetails = mDta.GetCaseKey(pi64CsCaseKey);

            Stage = "Get Doc Field";
            ggFdaCls fdaForms = new(pvntForms);
            dgDocFld objDocFields = new();

            Stage = "Get Conversion Table Information";
            ggFdaCls fdaTableInfo = mDta.GetTableInfo();


            int lngDocKey = fdaForms.Lng["flngDocKey"];

            string strLastUpdate = objDocFields.Str(lngDocKey, fdaTableInfo.Str["LastDate"]);
            string strRequestType = objDocFields.Str(lngDocKey, fdaTableInfo.Str["RequestType"]);


            Stage = "Add Doc";
            if (fdaTableInfo.Str["LastDate"] == strLastUpdate && fdaTableInfo.Str["RequestType"] == strRequestType)
            { 
                Execute_yaCsIga_Add(pi64CsInterGovActionKey: out _,
                                    plngFolderKey: out _,
                                    pvntIntergovForms: ref pvntForms,
                                    pi64CsCaseKey: pi64CsCaseKey,
                                    pstrCsIntergovAction: pstrcsintergovtype,
                                    pstrJurisdiction: pstrRequestType,
                                    plngCustomerKeyJurisdiction: plngCustomerKeyJurisdiction,
                                    pstrCountryJurisdiction: pstrCountryCode,
                                    pstrStateJurisdiction: pstrStateCode,
                                    pstrCountyJurisdiction: pstrLocalCode,
                                    pstrExternalId: pstrExternalId,
                                    pstrReason: pstrRequestType);
             }

        }
        #endregion

        #region Private Functions
        #endregion

        #region BO Calls              
        private void Execute_yaCsIga_Add(out long pi64CsInterGovActionKey,
                                         out int plngFolderKey,
                                         ref object pvntIntergovForms,
                                         long pi64CsCaseKey,
                                         string pstrCsIntergovAction,
                                         string pstrJurisdiction,
                                         int plngCustomerKeyJurisdiction,
                                         string pstrCountryJurisdiction = "",
                                         string pstrStateJurisdiction = "",
                                         string pstrCountyJurisdiction = "",
                                         string pstrExternalId = "",
                                         string pstrOwner = "",
                                         DateTime pdtmDue = default,
                                         string pstrSource = "",
                                         long pi64SourceKey = 0,
                                         string pstrReason = "")
        {
            var msg = new Fast.ggMsg.ggMsgObj(95, false);
            msg.BusinessObject = "yaCsIga.Add";
            msg.AddObj("pvntIntergovForms", pvntIntergovForms);
            msg.AddI64("pi64CsCaseKey", pi64CsCaseKey);
            msg.AddStr("pstrCsIntergovAction", pstrCsIntergovAction);
            msg.AddStr("pstrJurisdiction", pstrJurisdiction);
            msg.AddLng("plngCustomerKeyJurisdiction", plngCustomerKeyJurisdiction);
            msg.AddStr("pstrCountryJurisdiction", pstrCountryJurisdiction);
            msg.AddStr("pstrStateJurisdiction", pstrStateJurisdiction);
            msg.AddStr("pstrCountyJurisdiction", pstrCountyJurisdiction);
            msg.AddStr("pstrExternalId", pstrExternalId);
            msg.AddStr("pstrOwner", pstrOwner);
            msg.AddDtm("pdtmDue", pdtmDue);
            msg.AddStr("pstrSource", pstrSource);
            msg.AddI64("pi64SourceKey", pi64SourceKey);
            msg.AddStr("pstrReason", pstrReason);
            ExecuteMessage(ref msg);
            pi64CsInterGovActionKey = msg.I64["pi64CsInterGovActionKey"];
            plngFolderKey = msg.Lng["plngFolderKey"];
            pvntIntergovForms = msg.Obj["pvntIntergovForms"];
        }

        #endregion

        #region Transaction Requirement
        public override Fast.ggBom.ggBomBas.TransactionSetting TransactionRequirement => Fast.ggBom.ggBomBas.TransactionSetting.Required;
        #endregion
    }
}

