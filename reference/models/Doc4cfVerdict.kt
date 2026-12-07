@Serializable
data class Doc4cfVerdict(
    val `schema_version`: String,
    val `passed`: Boolean,
    val `source_sha256`: String,
    val `findings`: List<Map<String, JsonElement>>,
)
