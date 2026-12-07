/// ConversionJob.to_dict() - identical shape for polling and WS frames.
public struct JobStatusMessage: Codable, Equatable, Sendable {
    /// Job id.
    public var id: String
    /// Input format.
    public var sourceFormat: String
    /// Original file name.
    public var name: String
    /// Source-derived title; null while queued.
    public var displayName: String?
    /// Job status.
    public var status: JobStatus
    /// Job creation time.
    public var createdAt: Int64
    /// Processing start time.
    public var startedAt: Int64?
    /// Completion time.
    public var finishedAt: Int64?
    /// Error message.
    public var error: String?
    /// Log lines.
    public var logs: [String]
    /// Most recent log line.
    public var lastLog: String?
    /// Slug of display_name, always *.corpus.
    public var resultFilename: String
    /// Archive available for download.
    public var downloadReady: Bool

    private enum CodingKeys: String, CodingKey {
        case id
        case sourceFormat = "source_format"
        case name
        case displayName = "display_name"
        case status
        case createdAt = "created_at"
        case startedAt = "started_at"
        case finishedAt = "finished_at"
        case error
        case logs
        case lastLog = "last_log"
        case resultFilename = "result_filename"
        case downloadReady = "download_ready"
    }

    public init(id: String, sourceFormat: String, name: String, displayName: String? = nil, status: JobStatus, createdAt: Int64, startedAt: Int64? = nil, finishedAt: Int64? = nil, error: String? = nil, logs: [String], lastLog: String? = nil, resultFilename: String, downloadReady: Bool) {
        self.id = id
        self.sourceFormat = sourceFormat
        self.name = name
        self.displayName = displayName
        self.status = status
        self.createdAt = createdAt
        self.startedAt = startedAt
        self.finishedAt = finishedAt
        self.error = error
        self.logs = logs
        self.lastLog = lastLog
        self.resultFilename = resultFilename
        self.downloadReady = downloadReady
    }
}
