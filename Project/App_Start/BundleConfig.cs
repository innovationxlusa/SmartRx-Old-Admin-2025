
using System.Web.Optimization;

namespace HRMS
{
    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {


            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                       "~/Plugins/madmin/js/jquery-1.10.2.min.js",
                       "~/Plugins/madmin/js/jquery-migrate-1.2.1.min.js",
                       "~/Plugins/madmin/js/jquery-ui.js"));

            bundles.Add(new ScriptBundle("~/bundles/madmin").Include(
                        "~/Plugins/madmin/vendors/bootstrap/js/bootstrap.min.js",
                        "~/Plugins/madmin/vendors/bootstrap-hover-dropdown/bootstrap-hover-dropdown.js",
                        "~/Plugins/madmin/js/html5shiv.js",
                        "~/Plugins/madmin/js/respond.min.js",
                        "~/Plugins/madmin/vendors/metisMenu/jquery.metisMenu.js",
                        "~/Plugins/madmin/vendors/slimScroll/jquery.slimscroll.js",
                        "~/Plugins/madmin/vendors/jquery-cookie/jquery.cookie.js",
                        "~/Plugins/madmin/vendors/jquery-notific8/jquery.notific8.min.js",
                        "~/Plugins/madmin/js/jquery.menu.js",
                        "~/Plugins/madmin/vendors/jquery-pace/pace.min.js",
                        "~/Plugins/madmin/vendors/holder/holder.js",
                        "~/Plugins/madmin/vendors/responsive-tabs/responsive-tabs.js",
                        "~/Plugins/madmin/vendors/jquery-news-ticker/jquery.newsTicker.min.js",
                        "~/Plugins/madmin/vendors/moment/moment.js",
                        "~/Plugins/madmin/vendors/bootstrap-datepicker/js/bootstrap-datepicker.js",
                        "~/Plugins/madmin/vendors/bootstrap-daterangepicker/daterangepicker.js",
                        "~/Plugins/madmin/vendors/bootstrap-datetimepicker/build/js/bootstrap-datetimepicker.js",
                        "~/Plugins/madmin/vendors/bootstrap-multiselect/js/bootstrap-multiselect.js",
                        "~/Plugins/madmin/js/main.js",
                        "~/Plugins/madmin/vendors/select2/select2.js"));

            bundles.Add(new ScriptBundle("~/bundles/OthersScripts").Include(
                    "~/Scripts/jquery.dataTables.js",
                    "~/Scripts/mustache.js",
                    "~/Plugins/Toastr/toastr.js",
                    "~/Plugins/BootstrapValidator/bootstrapValidator.min.js",
                    "~/Scripts/site.common.js",
                    
                    "~/Plugins/bootbox/bootbox.min.js",
                    "~/Plugins/ladda/spin.js",
                    "~/Plugins/ladda/ladda.min.js",
                    "~/Plugins/countdown/jquery.countdown.js",
                    "~/Plugins/tinymce/tinymce.min.js",
                    "~/Plugins/marquee/jquery.marquee.js",
                    "~/Plugins/qrcode/qrcode.js",
                    "~/Plugins/madmin/js/jquery.confirm.min.js",
                    "~/Plugins/madmin/vendors/jquery-maskedinput/jquery-maskedinput.js",
                    "~/Plugins/madmin/js/highcharts.js",
                    "~/Plugins/madmin/vendors/jquery-highcharts/funnel.js",
                    "~/Plugins/madmin/vendors/chart.js/Chart.min.js",
                    "~/Plugins/madmin/vendors/bootstrap-wysihtml5/bootstrap3-wysihtml5.all.min.js",
                    "~/Plugins/madmin/vendors/summernote/summernote.js",                    
                    "~/Scripts/site.all.combo.js",                    
                    "~/Plugins/madmin/vendors/DataTables/extensions/TableTools/js/dataTables.tableTools.js",
                    "~/Plugins/CircularNavigation/CircularNavigation/js/polyfills.js",
                    "~/Scripts/vash.min.js",
                    "~/Plugins/Validation/iValidation.js",
                    "~/Scripts/jquery.qrcode.min.js",
                    "~/Scripts/qrcode.js",
                     "~/Scripts/moment.min.js",
                    "~/Scripts/fullcalendar.min.js"
                    ));


            bundles.Add(new ScriptBundle("~/bundles/application").Include(
                   "~/Scripts/tax.js"
                   ));

            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Plugins/madmin/vendors/jquery-ui-1.10.4.custom/css/ui-lightness/jquery-ui-1.10.4.custom.min.css",
                      "~/fonts/GoogleOpenSans/font-css.css",
                      "~/Plugins/madmin/vendors/font-awesome/css/font-awesome.css",
                      "~/Plugins/madmin/vendors/bootstrap/css/bootstrap.min.css",
                      "~/Plugins/madmin/vendors/animate.css/animate.css",
                      "~/Plugins/madmin/vendors/jquery-pace/pace.css",
                      "~/Plugins/madmin/vendors/iCheck/skins/all.css",
                      "~/Plugins/madmin/vendors/jquery-notific8/jquery.notific8.min.css",
                      "~/Plugins/madmin/vendors/bootstrap-daterangepicker/daterangepicker-bs3.css",
                      "~/Plugins/madmin/vendors/bootstrap-multiselect/css/bootstrap-multiselect.css",
                      "~/Plugins/madmin/css/themes/style2/yellow-blue.css",
                      "~/Plugins/madmin/css/style-responsive.css",
                      "~/Content/jquery.dataTables.css",
                      "~/Content/bootstrapValidator.min.css",
                      "~/Plugins/Toastr/toastr.css",
                      "~/Plugins/BootstrapValidator/bootstrapValidator.css",
                      "~/Content/bootstrapWraper.css",
                "~/Content/site.css",
                      "~/Plugins/ladda/ladda-themeless.min.css",
                      "~/Plugins/ladda/ladda-themeless.min.css",
                      "~/Plugins/madmin/vendors/bootstrap-wysihtml5/bootstrap3-wysihtml5.min.css",
                      "~/Plugins/madmin/vendors/summernote/summernote.css",
                      "~/Plugins/madmin/vendors/DataTables/extensions/TableTools/css/dataTables.tableTools.css",
                      "~/Content/fullcalendar.min.css"

                      ));


        }
    }
}
