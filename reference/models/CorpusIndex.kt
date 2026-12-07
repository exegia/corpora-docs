@Serializable
data class CorpusIndex(
    val `toc`: JsonElement,
    val `sections`: IndexSections?,
    val `node_types`: List<NodeTypeCount>,
)
