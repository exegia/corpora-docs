@Serializable
data class CorpusManifest(
    val `format`: String,
    val `name`: String,
    val `document_type`: DocumentType,
    val `document_type_version`: String,
    val `slot_type`: String,
    val `language`: String?,
    val `licence`: String?,
    val `source_format`: SourceFormat,
    val `source_sha256`: String,
    val `tei_sha256`: String,
    val `tools`: Map<String, String>,
)
