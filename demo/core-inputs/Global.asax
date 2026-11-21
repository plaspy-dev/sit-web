<%@ Application Language="C#" %>
<script runat="server">
protected void Application_Start(object sender, System.EventArgs args) {
    BundleConfig.RegisterBundles(System.Web.Optimization.BundleTable.Bundles);
}
</script>
