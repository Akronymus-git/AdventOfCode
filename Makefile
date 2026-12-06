ARG_YEAR := $(word 1,$(MAKECMDGOALS))
ARG_DAY  := $(word 2,$(MAKECMDGOALS))
ARG_PART := $(word 3,$(MAKECMDGOALS))

W_YEAR := $(if $(ARG_YEAR),$(ARG_YEAR),[0-9][0-9][0-9][0-9])
W_DAY  := $(if $(ARG_DAY),$(ARG_DAY),[0-9]*)
W_PART := $(if $(ARG_PART),$(ARG_PART),part_[12])

TARGETS := $(sort $(wildcard $(W_YEAR)/$(W_DAY)/$(W_PART).fsx))

.DEFAULT_GOAL := all
.PHONY: all
all:
	@for file in $(TARGETS); do \
	    (echo "$$file" && cd "$$(dirname "$$file")" && dotnet fsi "$$(basename "$$file")"); \
	done

ifneq ($(ARG_YEAR),)
$(ARG_YEAR): all
.PHONY: $(ARG_YEAR)
endif

ifneq ($(ARG_DAY)$(ARG_PART),)
$(ARG_DAY) $(ARG_PART):
	@:
.PHONY: $(ARG_DAY) $(ARG_PART)
endif