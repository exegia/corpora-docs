@Serializable
data class IndexItem(
    val `title`: String,
    val `ref`: String,
    val `otype`: String?,
    val `child_count`: Long?,
    val `nodes`: Long?,
    val `words`: Long?,
    val `truncated`: Boolean?,
    val `children`: List<SectionEntry>,
)
