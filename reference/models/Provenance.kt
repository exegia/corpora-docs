@Serializable
data class Provenance(
    val `method`: String,
    val `agent`: String?,
    val `sources`: List<Source>,
    val `derived_from`: List<Reference>,
)
