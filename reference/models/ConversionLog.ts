/** Log entry emitted by a conversion step. */
export interface ConversionLog {
  /** Pipeline step. */
  step: ConversionStepId
  /** Log message. */
  text: string
  /** Severity level. */
  tone: LogTone
}
