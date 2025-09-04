using OfficeOpenXml;

namespace License.Compat
{
    internal class LicenseContext : EPPlusLicense
    {
        private object nonCommercial;

        public LicenseContext(object nonCommercial)
        {
            this.nonCommercial = nonCommercial;
        }
    }

    internal class EPPlusLicense
    {
    }
}