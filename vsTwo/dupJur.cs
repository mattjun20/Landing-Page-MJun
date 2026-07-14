using Fast.ggCal;
using Fast.ggFda;
using System.Data.SqlClient;

namespace AE.AE_yaIrg
{
    public sealed class DupContChk : Fast.ggBom.ggBomBas
    {
        /// <summary>
        /// Check duplicate jurisdictions connected IRG contacts
        /// </summary>
        AE_yaIrgDta mDta = new AE_yaIrgDta();

        #region Execute
        /// <summary>
        /// Dynamic calc to check there are no duplicate jurisdiction connected with IRG contacts.
        /// </summary>
        /// <param name="pstrCsIntergovJurisdiction">Jurisdiction of child support agency</param>
        /// <param name="plngCsIntergovContactKey">contact key associated with jurisdiction</param>

        public void Execute(string pstrCsIntergovJurisdiction, out int plngCsIntergovContactKey)
        {
            Stage = "Get Contact and Type With The Same Jurisdiction";
            ggFdaCls fdaDupJurisdiction = mDta.GetDupCont(pstrCsIntergovJurisdiction);
            if (fdaDupJurisdiction.RowCount() == 1)
            {
                fdaDupJurisdiction.MoveFirst();
                plngCsIntergovContactKey = fdaDupJurisdiction.Lng["fi64CsIntergovContactKey"];
            }
            else
            {
                plngCsIntergovContactKey = 0;
            }
        }
        #endregion

        #region Transaction Requirement
        public override TransactionSetting TransactionRequirement => TransactionSetting.Supported;
        #endregion
    }
}


