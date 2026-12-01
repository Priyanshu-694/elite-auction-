namespace EliteAuctions
{
    public partial class CreateAuction
    {
        protected global::System.Web.UI.WebControls.Panel pnlCreateError;
        protected global::System.Web.UI.WebControls.Literal litCreateError;
        protected global::System.Web.UI.WebControls.Panel pnlStep1;
        protected global::System.Web.UI.WebControls.TextBox txtTitle;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvTitle;
        protected global::System.Web.UI.WebControls.TextBox txtOrganizer;
        protected global::System.Web.UI.WebControls.RequiredFieldValidator rfvOrganizer;
        protected global::System.Web.UI.WebControls.TextBox txtAuctionDate;

        protected global::System.Web.UI.WebControls.Panel pnlStep2;
        protected global::System.Web.UI.WebControls.DropDownList ddlSport;
        protected global::System.Web.UI.WebControls.DropDownList ddlTimerSeconds;

        protected global::System.Web.UI.WebControls.Panel pnlStep3;
        protected global::System.Web.UI.WebControls.TextBox txtPurse;
        protected global::System.Web.UI.WebControls.TextBox txtMinBidIncrement;

        protected global::System.Web.UI.WebControls.Panel pnlStep4;
        protected global::System.Web.UI.WebControls.TextBox txtTotalTeams;
        protected global::System.Web.UI.WebControls.TextBox txtSquadSize;
        protected global::System.Web.UI.WebControls.TextBox txtMinPlayers;

        protected global::System.Web.UI.WebControls.Panel pnlStep5;
        protected global::System.Web.UI.WebControls.Literal litSummaryName;
        protected global::System.Web.UI.WebControls.Literal litSummarySport;
        protected global::System.Web.UI.WebControls.Literal litSummaryPurse;
        protected global::System.Web.UI.WebControls.Literal litSummaryTeams;
        protected global::System.Web.UI.WebControls.Literal litGeneratedCode;

        protected global::System.Web.UI.WebControls.Button btnBack;
        protected global::System.Web.UI.WebControls.Button btnNext;
    }
}
