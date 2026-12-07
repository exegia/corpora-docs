/// Corpus archive imported into a project, with conversion metadata from the corpora-py contract.
public struct CorpusDocument: Codable, Equatable, Sendable {
    /// Record identity.
    public var id: UUID
    /// Owning project.
    public var projectId: UUID
    /// Corpus name.
    public var name: String
    /// Origin: upload or huggingface.
    public var source: CorpusSource
    /// Storage path for uploads, the full URL for Hugging Face.
    public var path: String
    /// Original filename.
    public var filename: String?
    /// Conversion job id for explore routes; null on uploads.
    public var jobId: String?
    /// Upload time.
    public var uploadedAt: Date
    /// Manifest type; null on legacy rows.
    public var corpusType: CorpusType?
    /// source_format as sent to POST /convert (text-fabric, tei, ...).
    public var sourceFormat: String?
    /// Licence from the manifest.
    public var licence: String?
    /// Language from the manifest.
    public var language: String?
    /// Archive size in bytes.
    public var sizeBytes: Int64?
    /// Document count.
    public var docsCount: Int64?
    /// Total node count.
    public var nodes: Int64?
    /// Total word count.
    public var words: Int64?
    /// Processing status.
    public var status: DocumentStatus?
    /// Conversion completion time.
    public var convertedAt: Date?
    /// Manifest description, captured at conversion time.
    public var description: String?
    /// toc.yml section rows captured at conversion time.
    public var toc: [CorpusTocSection]?

    private enum CodingKeys: String, CodingKey {
        case id
        case projectId = "project_id"
        case name
        case source
        case path
        case filename
        case jobId = "job_id"
        case uploadedAt = "uploaded_at"
        case corpusType = "corpus_type"
        case sourceFormat = "source_format"
        case licence
        case language
        case sizeBytes = "size_bytes"
        case docsCount = "docs_count"
        case nodes
        case words
        case status
        case convertedAt = "converted_at"
        case description
        case toc
    }

    public init(id: UUID, projectId: UUID, name: String, source: CorpusSource, path: String, filename: String? = nil, jobId: String? = nil, uploadedAt: Date, corpusType: CorpusType? = nil, sourceFormat: String? = nil, licence: String? = nil, language: String? = nil, sizeBytes: Int64? = nil, docsCount: Int64? = nil, nodes: Int64? = nil, words: Int64? = nil, status: DocumentStatus? = nil, convertedAt: Date? = nil, description: String? = nil, toc: [CorpusTocSection]? = nil) {
        self.id = id
        self.projectId = projectId
        self.name = name
        self.source = source
        self.path = path
        self.filename = filename
        self.jobId = jobId
        self.uploadedAt = uploadedAt
        self.corpusType = corpusType
        self.sourceFormat = sourceFormat
        self.licence = licence
        self.language = language
        self.sizeBytes = sizeBytes
        self.docsCount = docsCount
        self.nodes = nodes
        self.words = words
        self.status = status
        self.convertedAt = convertedAt
        self.description = description
        self.toc = toc
    }
}
