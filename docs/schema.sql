DROP TABLE IF EXISTS appointment_services CASCADE;
DROP TABLE IF EXISTS appointments CASCADE;
DROP TABLE IF EXISTS services CASCADE;
DROP TABLE IF EXISTS pet_vaccinations CASCADE;
DROP TABLE IF EXISTS pets CASCADE;
DROP TABLE IF EXISTS owners CASCADE;
DROP TABLE IF EXISTS service_categories CASCADE;
DROP TABLE IF EXISTS vets CASCADE;
DROP TABLE IF EXISTS specializations CASCADE;
DROP TABLE IF EXISTS vaccinations CASCADE;
DROP TABLE IF EXISTS breeds CASCADE;
DROP TABLE IF EXISTS species CASCADE;

CREATE TABLE species (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE breeds (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    species_id INTEGER NOT NULL,
    name VARCHAR(100) NOT NULL,
    size_category VARCHAR(20),
    avg_weight_min NUMERIC(5, 2),
    avg_weight NUMERIC(5, 2),
    avg_weight_max NUMERIC(5, 2),
    avg_lifespan_years NUMERIC(4, 1),
    description TEXT,
    CONSTRAINT fk_breeds_species
        FOREIGN KEY (species_id) REFERENCES species (id)
        ON DELETE RESTRICT,
    CONSTRAINT uq_breeds_species_name UNIQUE (species_id, name),
    CONSTRAINT chk_breeds_size CHECK (
        size_category IS NULL OR size_category IN ('Small', 'Medium', 'Large')
    ),
    CONSTRAINT chk_breeds_weight_range CHECK (
        avg_weight_min IS NULL OR avg_weight_max IS NULL OR avg_weight_min <= avg_weight_max
    ),
    CONSTRAINT chk_breeds_weight_avg CHECK (
        avg_weight IS NULL
        OR (avg_weight_min IS NULL OR avg_weight >= avg_weight_min)
           AND (avg_weight_max IS NULL OR avg_weight <= avg_weight_max)
    )
);

CREATE TABLE specializations (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE,
    description TEXT
);

CREATE TABLE vets (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    full_name VARCHAR(200) NOT NULL,
    specialization_id INTEGER,
    email VARCHAR(100),
    phone VARCHAR(30),
    CONSTRAINT fk_vets_specialization
        FOREIGN KEY (specialization_id) REFERENCES specializations (id)
        ON DELETE SET NULL
);

CREATE TABLE service_categories (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE vaccinations (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    description VARCHAR(300) NOT NULL,
    validity_period_days INTEGER NOT NULL,
    CONSTRAINT uq_vaccinations_description UNIQUE (description),
    CONSTRAINT chk_vaccinations_validity CHECK (validity_period_days > 0)
);

CREATE TABLE owners (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    full_name VARCHAR(200) NOT NULL,
    address VARCHAR(300),
    email VARCHAR(100),
    phone VARCHAR(30) NOT NULL
);

CREATE TABLE pets (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    owner_id INTEGER NOT NULL,
    breed_id INTEGER,
    name VARCHAR(100) NOT NULL,
    birth_date DATE,
    weight NUMERIC(5, 2),
    notes TEXT,
    CONSTRAINT fk_pets_owner
        FOREIGN KEY (owner_id) REFERENCES owners (id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_pets_breed
        FOREIGN KEY (breed_id) REFERENCES breeds (id)
        ON DELETE SET NULL,
    CONSTRAINT chk_pets_weight CHECK (weight IS NULL OR weight > 0)
);

CREATE TABLE pet_vaccinations (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    pet_id INTEGER NOT NULL,
    vaccination_id INTEGER NOT NULL,
    administered_at DATE NOT NULL,
    expires_at DATE,
    CONSTRAINT fk_pet_vaccinations_pet
        FOREIGN KEY (pet_id) REFERENCES pets (id)
        ON DELETE CASCADE,
    CONSTRAINT fk_pet_vaccinations_vaccination
        FOREIGN KEY (vaccination_id) REFERENCES vaccinations (id)
        ON DELETE RESTRICT,
    CONSTRAINT uq_pet_vaccinations_pet_vaccination_date
        UNIQUE (pet_id, vaccination_id, administered_at),
    CONSTRAINT chk_pet_vaccinations_expires CHECK (
        expires_at IS NULL OR expires_at >= administered_at
    )
);

CREATE TABLE services (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name VARCHAR(200) NOT NULL,
    category_id INTEGER NOT NULL,
    price NUMERIC(10, 2),
    duration_minutes INTEGER,
    description TEXT,
    CONSTRAINT fk_services_category
        FOREIGN KEY (category_id) REFERENCES service_categories (id)
        ON DELETE RESTRICT,
    CONSTRAINT chk_services_price CHECK (price IS NULL OR price >= 0),
    CONSTRAINT chk_services_duration CHECK (duration_minutes IS NULL OR duration_minutes > 0)
);

CREATE TABLE appointments (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    pet_id INTEGER NOT NULL,
    vet_id INTEGER NOT NULL,
    scheduled_at TIMESTAMP NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'Scheduled',
    notes TEXT,
    CONSTRAINT fk_appointments_pet
        FOREIGN KEY (pet_id) REFERENCES pets (id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_appointments_vet
        FOREIGN KEY (vet_id) REFERENCES vets (id)
        ON DELETE RESTRICT,
    CONSTRAINT chk_appointments_status CHECK (
        status IN ('Scheduled', 'InProgress', 'Completed', 'Cancelled', 'NoShow')
    )
);

CREATE TABLE appointment_services (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    appointment_id INTEGER NOT NULL,
    service_id INTEGER NOT NULL,
    quantity INTEGER NOT NULL DEFAULT 1,
    unit_price NUMERIC(10, 2) NOT NULL,
    CONSTRAINT fk_appointment_services_appointment
        FOREIGN KEY (appointment_id) REFERENCES appointments (id)
        ON DELETE CASCADE,
    CONSTRAINT fk_appointment_services_service
        FOREIGN KEY (service_id) REFERENCES services (id)
        ON DELETE RESTRICT,
    CONSTRAINT chk_appointment_services_quantity CHECK (quantity > 0),
    CONSTRAINT chk_appointment_services_price CHECK (unit_price >= 0)
);

CREATE INDEX idx_breeds_species ON breeds (species_id);
CREATE INDEX idx_vets_specialization ON vets (specialization_id);
CREATE INDEX idx_pets_owner ON pets (owner_id);
CREATE INDEX idx_pets_breed ON pets (breed_id);
CREATE INDEX idx_pet_vaccinations_pet ON pet_vaccinations (pet_id);
CREATE INDEX idx_pet_vaccinations_vaccination ON pet_vaccinations (vaccination_id);
CREATE INDEX idx_services_category ON services (category_id);
CREATE INDEX idx_appointments_pet ON appointments (pet_id);
CREATE INDEX idx_appointments_vet ON appointments (vet_id);
CREATE INDEX idx_appointments_status ON appointments (status);
CREATE INDEX idx_appointments_scheduled_at ON appointments (scheduled_at);
CREATE INDEX idx_appointment_services_appointment ON appointment_services (appointment_id);
CREATE INDEX idx_appointment_services_service ON appointment_services (service_id);