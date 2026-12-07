@Serializable
data class License(
    val `id`: String,
    val `title`: String,
    val `url`: String?,
    val `domain_content`: Boolean,
    val `domain_data`: Boolean,
    val `domain_software`: Boolean,
    val `family`: String?,
    val `maintainer`: String?,
    val `status`: LicenseStatus,
    val `is_generic`: Boolean,
    val `legacy_ids`: List<String>?,
    val `od_conformance`: LicenseConformance?,
    val `osd_conformance`: LicenseConformance?,
    val `full_text`: String?,
    val `created_at`: String,
    val `updated_at`: String?,
)
