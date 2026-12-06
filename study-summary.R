args <- commandArgs(trailingOnly = TRUE)
if (length(args) != 1L) stop("Usage: Rscript study-summary.R <log directory>")
read_log <- function(name) {
  file <- file.path(args[1], name)
  if (!file.exists(file)) stop("Missing file: ", file)
  read.csv(file, colClasses = "character")
}

tests <- read_log("letterrun-assessment.csv")
attempts <- read_log("letterrun-attempts.csv")
people <- sort(unique(c(tests$participant, attempts$participant)))
phases <- c("pre", "immediate", "delayed")
sessions <- split(tests, tests$session)
scores <- data.frame(participant = people)
for (phase in phases) scores[[phase]] <- rep(NA_integer_, length(people))
for (session in sessions) {
  if (nrow(session) != 14L || length(unique(session$word)) != 14L) next
  person <- match(session$participant[1], people)
  phase <- session$phase[1]
  if (phase %in% phases && is.na(scores[person, phase])) {
    scores[person, phase] <- sum(as.integer(session$correct))
  }
}
scores$immediate_change <- scores$immediate - scores$pre
scores$delayed_change <- scores$delayed - scores$pre
print(scores)
print(data.frame(
  phase = phases,
  completed = colSums(!is.na(scores[phases])),
  missing = colSums(is.na(scores[phases])),
  mean_score = colMeans(scores[phases], na.rm = TRUE)
))
print(with(attempts, table(mode, correct)))
